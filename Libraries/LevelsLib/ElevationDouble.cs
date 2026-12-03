using Autodesk.Revit.DB;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace Libraries.LevelsLib
{
    //[Obsolete("Используйте ElevationToLevel")]
    /// <summary>
    /// Уровни в виде double, для сравнения отметок элементов с отметками уровней
    /// </summary>
    /// <param name="doc"></param>
    /// <param name="zElement"></param>
    public class ElevationDouble(Document doc, double zElement)
    {
        /// <summary>
        /// Над каким уровнем высотная отметка объекта в виде double
        /// </summary>
        /// <returns></returns>
        public Level AboveLevel()
        {
            // Получаем уровни из кэша вместе с уже округлёнными отметками
            List<CachedLevelInfo> levels = LevelCache.GetSortedLevelInfos(doc);

            if (levels.Count == 0)
            {
                string message = $@"
В активном документе отсутствуют уровни.

Или активный документ без уровней,
или вы не создали уровни в проекте.

После исправления ошибки
запустите код заново.";

                TaskDialog.Show("Ошибка", message);
                return null;
            }

            // Округляем отметку элемента ТОЧНО ТАК ЖЕ, как округлялись отметки уровней в LevelCache.
            // Это убирает микропогрешности double (на уровне 1e-15) при совпадении высот.
            double roundedZElement = Math.Round(
                                                zElement,
                                                LevelCache.ElevationPrecisionDigits,
                                                MidpointRounding.AwayFromZero
                                                );


            // Самый нижний уровень
            CachedLevelInfo lowLevelInfo = levels[0];

            // Проверка, если элемент ниже самого нижнего уровня
            if (roundedZElement < lowLevelInfo.RoundedElevation)
            {
                return lowLevelInfo.Level;
            }

            // Так как уровни отсортированы по возрастанию, идём с конца (от верхних уровней к нижним).
            // Первый же уровень, чья отметка <= отметки элемента, и есть искомый (включая точное совпадение).
            for (int i = levels.Count - 1; i >= 0; i--)
            {
                if (levels[i].RoundedElevation <= roundedZElement)
                {
                    return levels[i].Level;
                }
            }

            return lowLevelInfo.Level;
        }
    }
}
