using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Electrical;
using Libraries.Collectors;
using Libraries.ErrorModelLib;
using Libraries.LevelsLib;
using Libraries.LevelsLib.UserWarningLevelsLib;
using Libraries.LocationLib;
using Libraries.LocationLib.UserWarningLocationLib;

namespace Libraries.ElectricsLib
{
    /// <summary>
    /// Нагрузки цепи
    /// </summary>
    public class LoadCircuit(Document doc, ErrorModel errorModel)
    {
        private readonly Document _doc = doc;
        private readonly ErrorModel _errorModel = errorModel;


        /// <summary>
        /// <para>Вспомогательный метод. Не для использования.</para>
        /// <para>Перечисляет все FamilyInstance из системы нагрузок как поток</para>
        /// </summary>
        public IEnumerable<FamilyInstance> EnumerateLoads(ElectricalSystem electricalSystem)
        {
            foreach (Element el in electricalSystem.Elements)
            {
                if (el is FamilyInstance fi)
                    yield return fi;
            }
        }


        /// <summary>
        /// Возвращает все элементы нагрузок цепи
        /// </summary>
        /// <param name="electricalSystem"></param>
        /// <returns></returns>
        public List<FamilyInstance> GetAllLoads(ElectricalSystem electricalSystem)
            => EnumerateLoads(electricalSystem).ToList();


        /// <summary>
        /// Возвращает первый элемент нагрузок цепи
        /// </summary>
        /// <param name="electricalSystem"></param>
        /// <returns></returns>
        public FamilyInstance GetFirstLoad(ElectricalSystem electricalSystem)
            => EnumerateLoads(electricalSystem).FirstOrDefault();


        /// <summary>
        /// Возвращает первый элемент нагрузок цепи соответствующий имени
        /// </summary>
        /// <param name="electricalSystem"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public FamilyInstance FirstWithName(ElectricalSystem electricalSystem, string name)
        {
            return EnumerateLoads(electricalSystem).FirstOrDefault(x => x.Name == name);
        }


        /// <summary>
        /// <para>Соответсвуют ли элементы нагрузок цепи</para>
        /// <para>указанной категории</para>
        /// </summary>
        /// <param name="electricalSystem"></param>
        /// <param name="builtInCategory"></param>
        /// <returns></returns>
        public bool IsCategory(ElectricalSystem electricalSystem, BuiltInCategory builtInCategory)
        {
            //int targetCategoryId = (int)builtInCategory;
            ElementId targetCategoryId = new ElementId(builtInCategory);

            foreach (var load in EnumerateLoads(electricalSystem))
            {
                if (load.Category.Id != targetCategoryId)
                    return false;
            }
            return true;
        }


        /// <summary>
        /// <para>Возвращает список элементов нагрузок цепи,</para>
        /// <para>которые не соответствуют указанной категории.</para>
        /// <para>Возвращается список не более 10 элементов</para>
        /// </summary>
        /// <param name="electricalSystem"></param>
        /// <param name="builtInCategory"></param>
        /// <returns></returns>
        public List<FamilyInstance> LoadsMismatchCategory(ElectricalSystem electricalSystem, BuiltInCategory builtInCategory)
        {
            List<FamilyInstance> mismatchLoads = [];

            ElementId targetCategoryId = new ElementId(builtInCategory);

            foreach (var load in EnumerateLoads(electricalSystem))
            {
                if (load.Category.Id != targetCategoryId)
                    mismatchLoads.Add(load);
            }
            return mismatchLoads.Count < 10 ? mismatchLoads : mismatchLoads.Take(10).ToList();
        }


        //Принимает в качестве параметра коллекцию условий в виде предикатов(Func<string, bool>).
        //Это позволит передавать любые условия для проверки.
        //bool isFound = CheckElectricalSystem(electricalSystem,
        //                                    name => name.Contains("Щит этажный"),                   // Условие 1
        //                                    name => name.Contains("Щит") && name.Contains("офис"));  // Условие 2
        //if (isFound)
        //    Console.WriteLine("Подходящая электрическая система найдена!");
        /// <summary>
        /// <para>возвращает true,</para>
        /// <para>если у нагрузки цепи,</para>
        /// <para>имя типоразмера семейства, удовлетворяет условиям,</para>
        /// <para>иначе false</para>
        /// </summary>
        public bool FamilyNameContain(ElectricalSystem electricalSystem, params Func<string, bool>[] conditions)
        {
            ElementSetIterator iterator = electricalSystem.Elements.ForwardIterator();
            while (iterator.MoveNext())
            {
                if (iterator.Current is FamilyInstance familyInstance)
                {
                    string familyName = familyInstance.Symbol.FamilyName;
                    foreach (var condition in conditions)
                    {
                        if (condition(familyName))
                        {
                            return true; // Условие выполнено
                        }
                    }
                }
            }
            return false; // Если ни одно условие не выполнено
        }



        /// <summary>
        /// Возвращает список уникальных уровней, на которых находятся нагрузки цепи.
        /// Если все нагрузки на одном уровне, список содержит один элемент.
        /// </summary>
        public List<Level> GetUniqueLevels(
                                            ElectricalSystem electricalSystem,
                                            AnyElementLevel anyElementLevel,
                                            List<LevelInfo> levelInfos
                                            )
        {
            List<Level> uniqueLevels = [];
            HashSet<ElementId> seenLevelIds = [];

            foreach (var load in EnumerateLoads(electricalSystem))
            {
                Level level = anyElementLevel.GetLevel(load, levelInfos);

                if (level == null)
                {
                    // Не найден уровень панели, показываем сообщение пользователю и завершаем код
                    _errorModel.UserWarning(new ElementHasNoLevel(_doc).MessageForUser(load));
                }

                if (level != null && seenLevelIds.Add(level.Id))
                {
                    uniqueLevels.Add(level);
                }
            }

            return uniqueLevels;
        }


        /// <summary>
        /// <para> Возвращает список XYZ точек размещения нагрузок цепи. </para>
        /// <para> Для линейных нагрузок (Curve) берется средняя точка линии. </para>
        /// </summary>
        /// <param name="electricalSystem"></param>
        /// <param name="locationAnyObject"></param>
        /// <returns></returns>
        public List<XYZ> GetXYZsLoads(ElectricalSystem electricalSystem, LocationAnyObject locationAnyObject)
        {
            List<XYZ> xYZs = [];

            if (electricalSystem == null || locationAnyObject == null)
                return xYZs;

            foreach (var load in EnumerateLoads(electricalSystem))
            {
                object location = locationAnyObject.GetSpatialElementOrLocationXyzOrLine(load);

                if (location == null)
                {
                    // Не найдена точка размещения нагрузки, показываем сообщение пользователю и завершаем код
                    _errorModel.UserWarning(new NoContainLocation().MessageForUser(load));
                    return null;
                }

                if (location is XYZ point)
                {
                    xYZs.Add(point);
                }
                else if (location is Curve curve)
                {
                    // Для линейных нагрузок (например, линейных светильников) берем середину кривой
                    xYZs.Add(curve.Evaluate(0.5, true));
                }
            }

            return xYZs;
        }
    }
}
