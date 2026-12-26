using Autodesk.Revit.DB;
using System.Reflection;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace Libraries.Collectors.Tests
{
    /// <summary>
    /// Выводит результаты методов класса LevelCollectorTests в окно
    /// </summary>
    public class LevelCollectorTests
    {
        /// <summary>
        /// Вывод результата метода GetSortedLevelInfos
        /// </summary>
        /// <param name="levelsInfos"></param>
        /// <param name="nameList"></param>
        public void ShowGetSortedLevelInfos(List<LevelInfo> levelsInfos, string nameList)
        {
            string result = $"{nameList} \n";

            foreach (LevelInfo levelsInfo in levelsInfos)
            {
                result += $"Уровень: {levelsInfo.Level.Name}, " +
                            $"имя: {levelsInfo.Name}, " +
                            $"elementId: {levelsInfo.Id}, " +
                            $"roundedElevation: {levelsInfo.RoundedElevation}, " +
                            $"roundedElevationLong: {levelsInfo.RoundedElevationLong} \n";
            }

            TaskDialog.Show("Список уровней", result);
        }

        /// <summary>
        /// Вывод результата метода GetSortedLevels
        /// </summary>
        /// <param name="levels"></param>
        /// <param name="nameList"></param>
        public void ShowGetSortedLevels(List<Level> levels, string nameList)
        {
            string result = $"{nameList} \n";

            foreach (Level level in levels)
            {
                result += $"имя уровня: {level.Name} \n";
            }

            TaskDialog.Show("Список уровней", result);
        }
       
        /// <summary>
        /// Вывод результата метода GetSortedLevelNames
        /// </summary>
        /// <param name="nameLevels"></param>
        /// <param name="nameList"></param>
        public void ShowGetSortedLevelNames(List<string> nameLevels, string nameList)
        {
            string result = $"{nameList} \n";

            foreach (string nameLevel in nameLevels)
            {
                result += $"имя уровня: {nameLevel} \n";
            }

            TaskDialog.Show("Список уровней", result);
        }


        /// <summary>
        /// Вывод результата метода GetNameElementId
        /// </summary>
        /// <param name="dictionary"></param>
        /// <param name="nameDictionary"></param>
        public void ShowGetNameElementId(Dictionary<string, ElementId> dictionary, string nameDictionary)
        {
            string result = $"{nameDictionary}\n";

            foreach (KeyValuePair<string, ElementId> kvp in dictionary)
            {
                if (kvp.Value != null)
                {
                    string ids = kvp.Value.ToString();
                    result += $"строка: {kvp.Key} - ElementId: {ids} \n";
                }
                else
                {
                    result += $"строка: {kvp.Key} - ElementId: (нету Id) \n";
                }
            }

            TaskDialog.Show(nameDictionary, result);
        }

        /// <summary>
        /// Вывод результата метода GetDoubleElementId
        /// </summary>
        /// <param name="dictionary"></param>
        /// <param name="nameDictionary"></param>
        public void ShowGetDoubleElementId(Dictionary<double, ElementId> dictionary, string nameDictionary)
        {
            string result = $"{nameDictionary}\n";

            foreach (KeyValuePair<double, ElementId> kvp in dictionary)
            {
                if (kvp.Value != null)
                {
                    string ids = kvp.Value.ToString();
                    result += $"отметка double: {kvp.Key} - ElementId: {ids} \n";
                }
                else
                {
                    result += $"отметка double: {kvp.Key} - ElementId: (нету Id) \n";
                }
            }

            TaskDialog.Show(nameDictionary, result);
        }

        /// <summary>
        /// Вывод результата метода GetNameLong
        /// </summary>
        /// <param name="dictionary"></param>
        /// <param name="nameDictionary"></param>
        public void ShowGetNameLong(Dictionary<string, long> dictionary, string nameDictionary)
        {
            string result = $"{nameDictionary}\n";

            foreach (KeyValuePair<string, long> kvp in dictionary)
            {
                result += $"имя уровня: {kvp.Key} - высотная отметка long: {kvp.Value} \n";
            }

            TaskDialog.Show(nameDictionary, result);
        }

        /// <summary>
        /// Вывод результата метода GetLongName
        /// </summary>
        /// <param name="dictionary"></param>
        /// <param name="nameDictionary"></param>
        public void ShowGetLongName(Dictionary<long, string> dictionary, string nameDictionary)
        {
            string result = $"{nameDictionary}\n";

            foreach (KeyValuePair<long, string > kvp in dictionary)
            {
                result += $"высотная отметка long: {kvp.Key} имя уровня: {kvp.Value} - \n";
            }

            TaskDialog.Show(nameDictionary, result);
        }

        /// <summary>
        /// Вывод результата метода ResetFields
        /// </summary>
        /// <param name="levelCollector"></param>
        public void ShowResetFields(LevelCollector levelCollector)
        {
            FieldInfo[] fields = typeof(LevelCollector)
                                            .GetFields(BindingFlags.Instance | BindingFlags.NonPublic);

            List<string> nonNullFields = new List<string>();

            foreach (FieldInfo field in fields)
            {
                // Пропускаем readonly поля (_doc, _elevationLongMultiplier)
                if (field.IsInitOnly)
                {
                    continue;
                }

                // Пропускаем значимые типы (struct, int, double и т.д.), они не могут быть null
                if (field.FieldType.IsValueType)
                {
                    continue;
                }

                if (field.GetValue(levelCollector) != null)
                {
                    nonNullFields.Add($"Поле {field.Name} не равно null");
                }
            }

            string result = nonNullFields.Count == 0
                                                    ? "Все кэширующие поля успешно сброшены в null."
                                                    : string.Join("\n", nonNullFields);

            TaskDialog.Show("Проверка сброса полей в null", result);
        }
    }
}



//В ревите нельзя вывести больше 7 окон подря с помощью TaskDialog, 8-е окно выдаст ошибку или не покажет.
//Поэтому закомментировал тесты, которые выводят окна с результатами.

//LevelCollector levelCollector = new(doc);

//List<LevelInfo> levelInfos = levelCollector.GetSortedLevelInfos();
//new LevelCollectorTests().ShowGetSortedLevelInfos(levelInfos, "Список уровней с предрасчитанными отметками");

//List<Level> levels = levelCollector.GetSortedLevels();
//new LevelCollectorTests().ShowGetSortedLevels(levels, "Cортированный список уровней");

//List<string> levelNames = levelCollector.GetSortedLevelNames();
//new LevelCollectorTests().ShowGetSortedLevelNames(levelNames, "Сортированный список имен уровней");

//Dictionary<string, ElementId> nameElementId = levelCollector.GetNameElementId();
//new LevelCollectorTests().ShowGetNameElementId(nameElementId, "Cловарь, где ключ — имя уровня, а значение — его ElementId");

//Dictionary<double, ElementId> doubleElementId = levelCollector.GetDoubleElementId();
//new LevelCollectorTests().ShowGetDoubleElementId(doubleElementId, "Cловарь, где ключ — высотная отметка уровня Double, а значение — его ElementId");

//Dictionary<string, long> nameLong = levelCollector.GetNameLong();
//new LevelCollectorTests().ShowGetNameLong(nameLong, "Cловарь, где ключ — имя уровня, а значение — высотная отметка уровня long");

//Dictionary<long, string> longName = levelCollector.GetLongName();
//new LevelCollectorTests().ShowGetLongName(longName, "Cловарь, где ключ — высотная отметка уровня long, а значение — имя уровня");

//levelCollector.ResetFields();  // очищаем поля класса LevelCollector, чтобы не держать их в памяти до закрытия Revit
//new LevelCollectorTests().ShowResetFields(levelCollector);
