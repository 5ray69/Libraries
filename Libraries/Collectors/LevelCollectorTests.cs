using Autodesk.Revit.DB;
using System.Reflection;
using UnassociatedWithLevel.LogicRevit.Collectors;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace Tests.CollectorsTests
{
    /// <summary>
    /// Выводит результаты методов класса LevelCollectorTests в окно
    /// </summary>
    public class LevelCollectorTests
    {
        /// <summary>
        /// Вывод результата метода GetSortedLevelInfos
        /// </summary>
        /// <param name="levelsInfo"></param>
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
        /// <param name="levels"></param>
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











            //FieldInfo[] fields = typeof(LevelCollector)
            //                        .GetFields(BindingFlags.Instance | BindingFlags.NonPublic);

            //string result = string.Empty;

            //foreach (FieldInfo field in fields)
            //{
            //    if (field.GetValue(levelCollector) != null)
            //    {
            //        result += $"Поле {field.Name} не равно null \n";
            //    }
            //}

            //if (result == string.Empty)
            //{
            //    result = "Все поля равны null.";
            //}

            //TaskDialog.Show("Проверка сброса полей в null", result);
        }
    }
}
