using Autodesk.Revit.DB;
using Libraries.ErrorModelLib;
using Libraries.LevelsLib.UserWarningLevelsLib;
using UnassociatedWithLevel.LogicRevit.Collectors;

namespace Libraries.LevelsLib
{
    /// <summary>
    /// Уровни в виде double, для сравнения отметок элементов с отметками уровней
    /// </summary>
    public class ElevationToLevel(ErrorModel errorModel)
    {
        private readonly ErrorModel _errorModel = errorModel;

        /// <summary>
        /// <para> Константа точности округления отметок в футах (6 знаков ≈ 0.0003 мм), </para>
        /// <para> используется и в LevelCache, и в ElevationDouble для идентичного округления </para>
        /// </summary>
        public const int ElevationPrecisionDigits = 6;

        /// <summary>
        /// Над каким уровнем высотная отметка объекта в виде double
        /// </summary>
        /// <returns></returns>
        public Level AboveLevel(double zElement, List<LevelInfo> levels)
        {
            // если в проекте нет уровней, то показываем предупреждение пользователю и завершаем код
            if (levels is null || levels.Count == 0)
            {
                _errorModel.UserWarning(new LevelsNotInProject().MessageForUser());
                return null;  // на эту строку код никогда не попадет
            }

            // Округляем отметку элемента ТОЧНО ТАК ЖЕ, как округлялись отметки уровней в LevelCache.
            // Это убирает микропогрешности double (на уровне 1e-15) при совпадении высот.
            double roundedZElement = Math.Round(
                                                zElement,
                                                ElevationPrecisionDigits,
                                                MidpointRounding.AwayFromZero
                                                );

            // Самый нижний уровень
            LevelInfo lowLevelDouble = levels[0];

            // Проверка, если элемент ниже самого нижнего уровня
            if (roundedZElement < lowLevelDouble.RoundedElevation)
            {
                return lowLevelDouble.Level;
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

            return lowLevelDouble.Level;
        }
    }
}
