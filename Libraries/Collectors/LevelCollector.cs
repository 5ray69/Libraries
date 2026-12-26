using Autodesk.Revit.DB;

namespace Libraries.Collectors
{
    /// <summary>
    /// Вспомогательная структура для хранения уровня и его предрасчитанной отметки
    /// </summary>
    public readonly struct LevelInfo(
                                        Level level,
                                        string name,
                                        ElementId id,
                                        double roundedElevation,
                                        long roundedElevationLong
                                        )
    {
        /// <summary>
        /// Уровень
        /// </summary>
        public Level Level { get; } = level;
        
        /// <summary>
        /// Имя уровня
        /// </summary>
        public string Name { get; } = name;

        /// <summary>
        /// ElementId уровня
        /// </summary>
        public ElementId Id { get; } = id;

        /// <summary>
        /// Округленная высотная отметка уровня double
        /// </summary>
        public double RoundedElevation { get; } = roundedElevation;

        /// <summary>
        /// Округленная высотная отметка уровня long
        /// </summary>
        public long RoundedElevationLong { get; } = roundedElevationLong;
    }


    /// <summary>
    /// Коллектор уровней
    /// </summary>
    public class LevelCollector
    {
        private readonly Document _doc;

        /// <summary>
        /// <para> Константа точности округления отметок в футах (6 знаков ≈ 0.0003 мм), </para>
        /// <para> используется и в LevelCollector, и в ElevationDouble для идентичного округления </para>
        /// </summary>
        public const int ElevationPrecisionDigits = 6;
        private readonly double _elevationLongMultiplier;

        private List<LevelInfo> _cachedLevelInfos;
        private List<Level> _cachedLevels;
        private List<string> _cachedNames;
        private Dictionary<string, ElementId> _levelDictionary;
        private Dictionary<double, ElementId> _elevationDict;
        private Dictionary<string, long> _namesElevations;
        private Dictionary<long, string> _elevationsNames;

        /// <summary>
        /// Коллектор уровней
        /// </summary>
        /// <param name="doc"></param>
        public LevelCollector(Document doc)
        {
            _doc = doc;
            
            double multiplier = 1.0;
            for (int i = 0; i < ElevationPrecisionDigits; i++)
            {
                multiplier *= 10.0;
            }
            _elevationLongMultiplier = multiplier;
        }

        /// <summary>
        /// Возвращает список уровней с предрасчитанными отметками (для быстрого поиска в ElevationDouble)
        /// </summary>
        /// <returns></returns>
        public List<LevelInfo> GetSortedLevelInfos()
        {
            if (_cachedLevelInfos is null)
            {
                FilteredElementCollector collector = new FilteredElementCollector(_doc)
                                                                .OfClass(typeof(Level));

                List<LevelInfo> infos = [];

                foreach (Element element in collector)
                {
                    if (element is Level level)
                    {
                        double elevation = level.Elevation;

                        double roundedElevation = Math.Round(
                                                            elevation,
                                                            ElevationPrecisionDigits,
                                                            MidpointRounding.AwayFromZero
                                                            );

                        long roundedElevationLong = (long)Math.Round(
                                                            elevation * _elevationLongMultiplier,
                                                            0,  //округление до 0 знаков после запятой (то есть до целого числа)
                                                            MidpointRounding.AwayFromZero
                                                            );

                        LevelInfo info = new LevelInfo(
                                                        level,
                                                        level.Name,
                                                        level.Id,
                                                        roundedElevation,
                                                        roundedElevationLong
                                                        );

                        infos.Add(info);
                    }
                }

                infos.Sort(CompareByElevation);
                _cachedLevelInfos = infos;
            }

            return _cachedLevelInfos;
        }


        /// <summary>
        /// Возвращает сортированный список уровней
        /// </summary>
        /// <returns></returns>
        public List<Level> GetSortedLevels()
        {
            if (_cachedLevels is null)
            {
                List<LevelInfo> infos = GetSortedLevelInfos();
                _cachedLevels = new List<Level>(infos.Count);

                for (int i = 0; i < infos.Count; i++)
                {
                    _cachedLevels.Add(infos[i].Level);
                }
            }

            return _cachedLevels;
        }

        /// <summary>
        /// <para> Возвращает сортированный список имен уровней. </para>
        /// <para> Между именами подвала, техэтажа и кровли пробелы, благодаря сортировке. </para>
        /// </summary>
        /// <returns></returns>
        public List<string> GetSortedLevelNames()
        {
            if (_cachedNames is null)
            {
                List<LevelInfo> infos = GetSortedLevelInfos();
                List<string> tempNames = new List<string>(infos.Count);

                for (int i = 0; i < infos.Count; i++)
                {
                    tempNames.Add(infos[i].Name);
                }

                // Между именами подвала, техэтажа и кровли пробелы, благодаря сортировке.
                MySort mySort = new MySort();
                _cachedNames = mySort.LevelNames(tempNames);
            }

            return _cachedNames;
        }

        /// <summary>
        /// Возвращает словарь, где ключ — имя уровня, а значение — его ElementId
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, ElementId> GetNameElementId()
        {
            if (_levelDictionary is null)
            {
                List<LevelInfo> infos = GetSortedLevelInfos();
                _levelDictionary = new Dictionary<string, ElementId>(infos.Count);

                for (int i = 0; i < infos.Count; i++)
                {
                    LevelInfo info = infos[i];
                    _levelDictionary[info.Name] = info.Id;
                }
            }

            return _levelDictionary;
        }

        /// <summary>
        /// <para> Возвращает словарь, где ключ — округлённая высотная отметка уровня, </para>
        /// <para> а значение — ElementId уровня </para>
        /// </summary>
        /// <returns></returns>
        public Dictionary<double, ElementId> GetDoubleElementId()
        {
            if (_elevationDict is null)
            {
                List<LevelInfo> infos = GetSortedLevelInfos();
                _elevationDict = new Dictionary<double, ElementId>(infos.Count);

                for (int i = 0; i < infos.Count; i++)
                {
                    LevelInfo info = infos[i];

                    if (!_elevationDict.ContainsKey(info.RoundedElevation))
                    {
                        _elevationDict.Add(info.RoundedElevation, info.Id);
                    }
                }
            }

            return _elevationDict;
        }

        /// <summary>
        /// Возвращает словарь, где ключ — имя уровня, а значение — высотная отметка уровня long
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, long> GetNameLong()
        {
            if (_namesElevations is null)
            {
                BuildNameElevationDictionaries();
            }

            return _namesElevations;
        }
         
        /// <summary>
        /// Возвращает словарь, где ключ — высотная отметка уровня long, а значение — имя уровня
        /// </summary>
        /// <returns></returns>
        public Dictionary<long, string> GetLongName()
        {
            if (_elevationsNames is null)
            {
                BuildNameElevationDictionaries();
            }

            return _elevationsNames;
        }


        /// <summary>
        /// <para> Возвращает отсортированный по возрастанию список уровней между двумя уровнями (включительно), </para>
        /// <para> заданными их ElementId. </para>
        /// </summary>
        /// <param name="bottomLevelId"></param>
        /// <param name="topLevelId"></param>
        /// <returns></returns>
        public List<LevelInfo> GetLevelInfosInRange(ElementId bottomLevelId, ElementId topLevelId)
        {
            List<LevelInfo> allInfos = GetSortedLevelInfos();
            List<LevelInfo> result = [];

            bool inRange = false;

            for (int i = 0; i < allInfos.Count; i++)
            {
                LevelInfo info = allInfos[i];
                bool isBoundary = (info.Id == bottomLevelId || info.Id == topLevelId);

                if (!inRange)
                {
                    if (isBoundary)
                    {
                        result.Add(info);

                        // Если передан один и тот же уровень (нижний == верхний) — сразу выходим
                        if (bottomLevelId == topLevelId)
                        {
                            break;
                        }

                        inRange = true;
                    }
                }
                else
                {
                    result.Add(info);

                    // Дошли до второй границы — выходим из цикла
                    if (isBoundary)
                    {
                        break;
                    }
                }
            }

            return result;
        }



        /// <summary>
        /// Возвращает отсортированный по возрастанию список уровней, 
        /// высотные отметки которых находятся в диапазоне [bottomElevation, topElevation] включительно.
        /// </summary>
        /// <param name="bottomElevation">Высотная отметка нижнего уровня (в футах)</param>
        /// <param name="topElevation">Высотная отметка верхнего уровня (в футах)</param>
        public List<LevelInfo> GetLevelInfosInRange(double bottomElevation, double topElevation)
        {
            // На случай, если аргументы переданы в обратном порядке (сначала верхний, потом нижний)
            if (bottomElevation > topElevation)
            {
                (bottomElevation, topElevation) = (topElevation, bottomElevation);
            }

            // Округляем границы точно так же, как это делается при построении LevelInfo
            long minElevLong = (long)Math.Round(
                bottomElevation * _elevationLongMultiplier,
                0,
                MidpointRounding.AwayFromZero
            );

            long maxElevLong = (long)Math.Round(
                topElevation * _elevationLongMultiplier,
                0,
                MidpointRounding.AwayFromZero
            );

            List<LevelInfo> allInfos = GetSortedLevelInfos();
            List<LevelInfo> result = [];

            for (int i = 0; i < allInfos.Count; i++)
            {
                LevelInfo info = allInfos[i];

                // Так как список отсортирован по возрастанию, 
                // как только вышли за верхнюю границу — прерываем цикл
                if (info.RoundedElevationLong > maxElevLong)
                {
                    break;
                }

                if (info.RoundedElevationLong >= minElevLong)
                {
                    result.Add(info);
                }
            }

            return result;
        }



        //Почему ResetFields() остаётся полезным:
        //1.Внутренние изменения документа: Если код в рамках одной команды создаёт,
        //удаляет или переименовывает уровень, или меняет его отметку внутри Transaction,
        //экземпляр LevelCollector не узнает об этом сам. Проверка !_cachedLevelInfos[0].Level.IsValidObject
        //сработает только если удалят самый первый уровень, а переименование или добавление нового уровня она пропустит.
        //Вызов ResetFields() после transaction.Commit() решает эту проблему без создания нового объекта коллектора.
        //2.Немодальные окна (Modeless Dialogs) и IExternalEventHandler: В таких сценариях экземпляр LevelCollector
        //обычно хранится в поле класса окна или сервиса на протяжении всей сессии работы пользователя
        //Сброс кэша при получении события DocumentChanged обновит данные без пересоздания зависимостей.
        //3.Защита от утечек памяти (Memory Leaks): Ссылки на объекты Autodesk.Revit.DB.Level удерживают
        //неуправляемые обёртки Revit API в памяти. Если объект LevelCollector передан куда-то и продолжает
        //жить после завершения основной логики, вызов ResetFields() гарантированно освободит ссылки на элементы Revit для сборщика мусора.

        /// <summary>
        /// Сброс данных
        /// </summary>
        public void ResetFields()
        {
            _cachedLevelInfos = null;
            _cachedLevels = null;
            _cachedNames = null;
            _levelDictionary = null;
            _elevationDict = null;
            _namesElevations = null;
            _elevationsNames = null;
        }

        /// <summary>
        /// Наполняет словари _namesElevations и _elevationsNames
        /// </summary>
        private void BuildNameElevationDictionaries()
        {
            List<LevelInfo> infos = GetSortedLevelInfos();
            _namesElevations = new Dictionary<string, long>(infos.Count);
            _elevationsNames = new Dictionary<long, string>(infos.Count);

            for (int i = 0; i < infos.Count; i++)
            {
                LevelInfo info = infos[i];
                _namesElevations[info.Name] = info.RoundedElevationLong;

                if (!_elevationsNames.ContainsKey(info.RoundedElevationLong))
                {
                    _elevationsNames.Add(info.RoundedElevationLong, info.Name);
                }
            }
        }

        /// <summary>
        /// Сравнивает double высотных отметок Elevation
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        private int CompareByElevation(LevelInfo a, LevelInfo b)
        {
            return a.RoundedElevation.CompareTo(b.RoundedElevation);
        }
    }
}
