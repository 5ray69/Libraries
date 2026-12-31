using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Libraries.ElectricsLib.UserWarningElectricsLib;
using Libraries.ErrorModelLib;
using Libraries.LevelsLib;

namespace Libraries.ElectricsLib
{
    /// <summary>
    /// После использования класса нужно отписаться от события
    /// </summary>
    public class Panels
    {
        private readonly Document _doc;
        private List<FamilyInstance> _cachedPanels;

        /// <summary>
        /// Основной конструктор для новых и обновленных плагинов.
        /// </summary>
        /// <param name="doc"></param>
        public Panels(Document doc)
        {
            _doc = doc;
        }

        /// <summary>
        ///  Устаревший конструктор. Подсветится предупреждением при компиляции.
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="uiApp"></param>
        [Obsolete("Передавайте только Document: new Panels(doc).", true)]
        public Panels(Document doc, UIApplication uiApp) : this(doc)
        {
        }

        /// <summary>
        /// После использования класса нужно отписаться от события, чтобы избежать утечек памяти.
        /// </summary>
        [Obsolete("Подписка на события удалена. Вызов этого метода больше не требуется.")]
        public void UnsubscribeEvent()
        {
        }

        /// <summary>
        /// Возвращает список всех панелей (с кэшированием в рамках жизни экземпляра).
        /// </summary>
        public IEnumerable<FamilyInstance> GetAll()
        {
            if (_cachedPanels == null) // первый вызов или сброшенный кэш
            {
                FilteredElementCollector collector = new FilteredElementCollector(_doc)
                                    .OfCategory(BuiltInCategory.OST_ElectricalEquipment)
                                    .WhereElementIsNotElementType()
                                    .OfClass(typeof(FamilyInstance));

                _cachedPanels = new List<FamilyInstance>();
                
                foreach (Element element in collector)
                {
                    if (element is FamilyInstance familyInstance)
                    {
                        _cachedPanels.Add(familyInstance);
                    }
                }
            }

            return _cachedPanels;
        }

        /// <summary>
        /// Найти панель по имени.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public FamilyInstance GetByName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return null;
            }

            foreach (FamilyInstance panel in GetAll())
            {
                if (panel.Name == name)
                {
                    return panel;
                }
            }

            return null;
        }

        /// <summary>
        /// Вернет первую панель, у которой значение параметра Имя панели равно строке.
        /// </summary>
        /// <param name="valueParameter"></param>
        /// <returns></returns>
        public FamilyInstance GetByParameterNamePanel(string valueParameter)
        {
            if (valueParameter == null)
            {
                return null;
            }

            foreach (FamilyInstance panel in GetAll())
            {
                Parameter param = panel.get_Parameter(BuiltInParameter.RBS_ELEC_PANEL_NAME);
                if (param != null && param.AsString() == valueParameter)
                {
                    return panel;
                }
            }
            return null;
        }


        /// <summary>
        /// Вернет первую панель, у которой значение параметра Имя панели содержит подстроку.
        /// </summary>
        /// <param name="valueParameterContain"></param>
        /// <returns></returns>
        public FamilyInstance GetByParameterNamePanelContain(string valueParameterContain)
        {
            if (string.IsNullOrEmpty(valueParameterContain))
            {
                return null;
            }

            foreach (FamilyInstance panel in GetAll())
            {
                Parameter param = panel.get_Parameter(BuiltInParameter.RBS_ELEC_PANEL_NAME);
                string valParam = param != null ? param.AsString() : null;
                if (valParam != null && valParam.Contains(valueParameterContain))
                {
                    return panel;
                }
            }

            return null;
        }

        /// <summary>
        /// Вернет первую панель, у которой подстрока до последней точки выделенная из значение параметра Имя панели равна подстроке.
        /// </summary>
        /// <param name="valueToLastDot"></param>
        /// <returns></returns>
        public FamilyInstance GetByParameterNamePanelLastDot(string valueToLastDot)
        {
            if (string.IsNullOrEmpty(valueToLastDot))
            {
                return null;
            }

            LevelAnyObject levelAnyObject = new (_doc);

            foreach (FamilyInstance panel in GetAll())
            {
                Parameter param = panel.get_Parameter(BuiltInParameter.RBS_ELEC_PANEL_NAME);
                string valParam = param != null ? param.AsString() : null;

                if (valParam == null || !valParam.Contains(valueToLastDot))
                {
                    continue;
                }

                //Если подстрока содержится в имени панели
                //'точка подключений' тоже содержится в 'точка подключений2', поэтому дальше будет проверка на строгое равенство
                int dotIndex = valParam.LastIndexOf('.');
                string valAfterLastDot = dotIndex >= 0
                                                        ? valParam.Substring(dotIndex + 1)  // подстрока после последней точки U1 (этаж)
                                                        : valParam;

                Level level = levelAnyObject.GetLevel(panel);
                string levelName = level != null ? level.Name : string.Empty;
                string levelAfterDotNumber = levelName.Length >= 3
                                                        ? levelName.Substring(1, 2)  // подстрока из имени уровня размещения семейства U1 (этаж)
                                                        : string.Empty;

                // Проверяем есть ли 'точка этаж' в имени панели и соответствует ли она уровню размещения семейства
                if (levelAfterDotNumber != valAfterLastDot || dotIndex <= 0)
                {
                    ErrorModel errorModel = new ErrorModel();
                    errorModel.UserWarning(new NoDotLevelInNamePanel().MessageForUser(_doc, panel));
                }

                if (dotIndex <= 0)
                {
                    continue;
                }

                string valParamToLastDot = valParam.Substring(0, dotIndex);  // подстрока после последней точки U1 (этаж)
                if (valParamToLastDot == valueToLastDot)
                {
                    return panel;
                }
            }

            return null;
        }

        /// <summary>
        /// Сброс кэша (если внутри одной команды были изменены или удалены панели).
        /// </summary>
        public void InvalidateCache()
        {
            _cachedPanels = null;
        }
    }
}
