using Autodesk.Revit.DB;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace Libraries.LevelsLib.Tests
{
    /// <summary>
    /// Выводит результаты методов класса AnyElementLevel в окно
    /// </summary>
    public class AnyElementLevelTests
    {
        /// <summary>
        /// Вывод результата метода GetLevel
        /// </summary>
        /// <param name="level"></param>
        /// <param name="str"></param>
        public void ShowGetLevel(Level level, string str = "Имя уровня")
        {
            TaskDialog.Show("Имя уровня", $"{str}: {level.Name}");
        }
    }
}


//Element anyElement = new ElementPicker(uiDoc).PickElement();
//List<LevelInfo> levelInfos = new LevelCollector(doc).GetSortedLevelInfos();
//Level level = new AnyElementLevel(doc, errorModel).GetLevel(anyElement, levelInfos);
//new AnyElementLevelTests().ShowGetLevel(level, "Имя уровня");
