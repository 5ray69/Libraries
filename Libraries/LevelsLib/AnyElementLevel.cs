using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Electrical;
using Libraries.Collectors;
using Libraries.ErrorModelLib;
using Libraries.LevelsLib.UserWarningLevelsLib;

namespace Libraries.LevelsLib
{
    /// <summary>
    /// Извлекает уровень любого объекта электрика
    /// </summary>
    /// <param name="doc"></param>
    /// <param name="errorModel"></param>
    public class AnyElementLevel(Document doc, ErrorModel errorModel)
    {
        private static readonly ElementId _detailComponentsId = new(BuiltInCategory.OST_DetailComponents);
        private static readonly ElementId _genericAnnotationId = new(BuiltInCategory.OST_GenericAnnotation);

        private readonly Document _doc = doc;
        private readonly ErrorModel _errorModel = errorModel;
        private readonly ElevationToLevel _elevationToLevel = new(errorModel);
        private readonly Dictionary<ElementId, Level> _viewGenLevelsCache = [];
        private readonly Dictionary<ElementId, Level> _levelsByIdCache = [];

        /// <summary>
        /// <para> Константа точности округления отметок в футах (6 знаков ≈ 0.0003 мм), </para>
        /// <para> используется и в LevelCache, и в ElevationDouble для идентичного округления </para>
        /// </summary>
        public const int ElevationPrecisionDigits = 6;


        /// <summary>
        /// <para>извлекает уровень, на котором находится любой объект электрика,</para>
        /// <para>включая семейства на грани (не привязанные к уровню) и аннотации</para>
        /// </summary>
        /// <param name="element"></param>
        /// <param name="levels"></param>
        /// <returns></returns>
        public Level GetLevel(Element element, List<LevelInfo> levels)
        {
            //НЕЛЬЗЯ МЕНЯТЬ ПОРЯДОК СЛЕДОВАНИЯ УСЛОВИЙ if
            //некоторые if подпадают под условия друг друга (семейства имеющие Host и HostFace)

            ElementId levelId = element.LevelId;

            // Проверка на наличие свойства LevelId и извлечение его значения
            //familyinstance, соед.детали кабельных лотков, соед.детали коробов
            // LevelId у тех, у кого семейство НЕ на основе рабочей плоскости/НЕ на грани
            //if (element.LevelId != null && element.LevelId.IntegerValue != -1 )
            if (levelId is not null && levelId != ElementId.InvalidElementId)
            {
                return FindLevelById(levelId, levels);
            }


            // HostFace is null у тех семейств, у которых рабочая плоскость это уровень, Размещены на уровне, а не на грани
            // Светильники, выключатели, розетки... и здесь полоса заземления, которая размещена на уровне
            if (
                element is FamilyInstance familyInstance
                && familyInstance.HostFace is null
                && familyInstance.Host is not null
                && element.Category is not null
                && element.Category.Id != _detailComponentsId         // элементы узлов
                && element.Category.Id != _genericAnnotationId        // типовые аннотации (стрелка выносок)
                )
            {
                return familyInstance.Host as Level;
            }


            // короба свойство ReferenceLevel
            if (element is Conduit conduit && conduit.ReferenceLevel is Level refLevel)
            {
                return refLevel;
            }


            // кабельные лотки свойство ReferenceLevel
            if (element is CableTray cableTray && cableTray.ReferenceLevel is Level referenceLevel)
            {
                return referenceLevel;
            }


            if (element is ElectricalSystem electricalSystem)
            {
                FamilyInstance baseEquipment = electricalSystem.BaseEquipment;
                if (baseEquipment is null) // цепь не подключена "код завершил работу" с предупреждением пользователю
                {
                    _errorModel.UserWarning(new Libraries.ElectricsLib.UserWarningElectricsLib.NoConnectCircuit().MessageForUser(electricalSystem));
                    return null;
                }

                // Определяем уровень щита через основной маршрут GetLevel.
                // Единая логика для щита и обычных семейств: baseEquipment имеет тип FamilyInstance.
                // Если щит привязан через LevelId — сработает самая первая проверка(FindLevelById), которая возьмет точный уровень из параметра щита.
                // Если щит размещен на рабочей плоскости уровня(HostFace == null) — сработает второе условие и вернет familyInstance.Host as Level.
                // Если щит размещен на грани стены или перекрытия(HostFace != null) — код дойдет до проверки FamilyInstance { HostFace: Reference }
                // и автоматически вызовет GetClosestLevel(baseEquipment, levels), определив уровень по нижней точке щита.
                return GetLevel(baseEquipment, levels);
            }


            // полоса заземления и другие семейства, размещенные на грани
            // если element это FamilyInstance и его свойство HostFace возвращает тип Reference (не null) - если возвращает тип Reference значит размещено на грани
            // синтаксис if использует шаблоны с условиями C# (8.0 и выше)
            // https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/patterns#property-patterns
            if (element is FamilyInstance { HostFace: Reference })
            {
                return GetClosestLevel(element, levels);
            }


            // Проверка на наличие OwnerViewId, принадлежности виду и тем, что OwnerView это ViewPlan исключаем возможность,
            // что аннотация не находится на ViewDrafting, ViewSection или ViewSheet

            // текстовые примечания, линии детализации, марки электрооборудования, марки осветительных приборов, марки помещений
            // марки нескольких категорий, марки коробов, типовые аннотации (стрелка выносок), элементы узлов, размеры
            //if (element.OwnerViewId != null && _doc.GetElement(element.OwnerViewId) is ViewPlan ownerView)
            //{
            //    return ownerView.GenLevel;
            //}
            if (
                element.OwnerViewId != null
                && element.OwnerViewId != ElementId.InvalidElementId
                && TryGetOwnerViewGenLevel(element.OwnerViewId, out Level ownerViewLevel)
                )
            {
                return ownerViewLevel;
            }

            return null;
        }
        

        /// <summary>
        /// <para>над каким уровнем находится элемент</para> 
        /// <para>у вертикальных объектов берется нижняя точка</para>
        /// </summary>
        /// <param name="element"></param>
        /// <param name="levels"></param>
        /// <returns></returns>
        public Level GetClosestLevel(Element element, List<LevelInfo> levels)
        {
            double zElement;

            if (element.Location is LocationCurve locationCurve)
            {
                // нижняя точка линии, та у которой значение высотной отметки меньше
                Curve curve = locationCurve.Curve;
                double startZ = curve.GetEndPoint(0).Z;
                double endZ = curve.GetEndPoint(1).Z;

                zElement = Math.Min(startZ, endZ);
            }
            else if(element.Location is LocationPoint locationPoint)
            {
                zElement = locationPoint.Point.Z;
            }
            else
            {
                // Запасной вариант: если у элемента нет ни линии, ни точки вставки,
                // пытаемся получить нижнюю границу его BoundingBox
                BoundingBoxXYZ boundingBox = element.get_BoundingBox(null);

                if (boundingBox == null)
                {
                    // если BoundingBox нет (например, пустое семейство), то показываем предупреждение пользователю и завершаем код
                    _errorModel.UserWarning(new ElementHasNoBoundingBox().MessageForUser(element));
                    return null;
                }

                zElement = boundingBox.Min.Z;
            }

            return _elevationToLevel.AboveLevel(zElement, levels);
        }


        /// <summary>
        /// Кэширует ElementId и Level видов ViewPlan аннотаций и подобных элементов
        /// </summary>
        /// <param name="ownerViewId"></param>
        /// <param name="genLevel"></param>
        /// <returns></returns>
        private bool TryGetOwnerViewGenLevel(ElementId ownerViewId, out Level genLevel)
        {
            // если ключ (ownerViewId) найден в словаре, TryGetValue записывает соответствующее значение в genLevel и возвращает true.
            if (_viewGenLevelsCache.TryGetValue(ownerViewId, out genLevel))
            {
                //если genLevel != null то получаем true, если genLevel == null, то получаем false
                return genLevel != null;
            }

            // Ключ ownerViewId не найден в словаре — получаем элемент из документа Revit.
            // Проверяем, является ли полученный элемент планом этажа (ViewPlan).
            if (_doc.GetElement(ownerViewId) is ViewPlan ownerView)
            {
                // Если это ViewPlan — записываем его свойство GenLevel в выходной параметр genLevel.
                genLevel = ownerView.GenLevel;
            }
            else
            {
                // если это не ViewPlan (например, ViewSection, ViewDrafting или ViewSheet) — записываем null.
                genLevel = null;
            }

            // Добавляем новую пару [ключ ownerViewId : значение genLevel] в словарь _viewGenLevelsCache.
            // Если ownerViewId принадлежал разрезу(ViewSection), листу(ViewSheet) или чертежному виду(ViewDrafting),
            // срабатывает ветка else (genLevel = null), и в словарь записывается пара[Id_Разреза: null].
            _viewGenLevelsCache[ownerViewId] = genLevel;

            // если genLevel != null то получаем true, если genLevel == null, то получаем false
            return genLevel != null;
        }

        /// <summary>
        /// Кэширует ElementId и Level
        /// </summary>
        /// <param name="levelId"></param>
        /// <param name="levels"></param>
        /// <returns></returns>
        private Level FindLevelById(ElementId levelId, List<LevelInfo> levels)
        {
            // если уровень уже встречался ранее, то он есть в словаре
            if (_levelsByIdCache.TryGetValue(levelId, out Level cachedLevel))
            {
                return cachedLevel;
            }

            Level foundLevel = null;

            // находим уровень в переданном списке levels
            for (int i = 0; i < levels.Count; i++)
            {
                if (levels[i].Level.Id == levelId)
                {
                    foundLevel = levels[i].Level;
                    break;
                }
            }

            // если уровня почему-то нет в списке levels, запрашиваем у Revit
            if (foundLevel == null)
            {
                foundLevel = _doc.GetElement(levelId) as Level;
            }

            // запоминаем результат в словарь
            _levelsByIdCache[levelId] = foundLevel;

            return foundLevel;
        }
    }
}
