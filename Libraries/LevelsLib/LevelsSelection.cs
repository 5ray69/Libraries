using Autodesk.Revit.DB;
using Libraries.Collectors;

namespace Libraries.LevelsLib
{
    /// <summary>
    /// Выбор уровней
    /// </summary>
    public class LevelsSelection
    {
        /// <summary>
        /// Возвращает уровень из списка уровней, у которого наивысшая отметка
        /// </summary>
        /// <param name="levels"></param>
        /// <returns></returns>
        public Level GetHighestLevel(List<Level> levels)
        {
            if (levels == null || levels.Count == 0)
            {
                return null;
            }

            // Не задаём начальное значение maxElevation = 0, тк список из одних подвальных уровней - 3.0, -6.0 вернёт неверный результат.
            // Вместо этого точкой отсчёта всегда берётся первый элемент списка levels[0].
            Level highestLevel = levels[0];
            double maxElevation = highestLevel.Elevation;

            //Если в списке всего один элемент, цикл for (который начинается с i = 1) просто не запустится, и метод мгновенно вернёт levels[0]
            for (int i = 1; i < levels.Count; i++)
            {
                Level currentLevel = levels[i];
                double currentElevation = currentLevel.Elevation;

                if (currentElevation > maxElevation)
                {
                    maxElevation = currentElevation;
                    highestLevel = currentLevel;
                }
            }

            return highestLevel;
        }


        /// <summary>
        /// <para> Возвращает уровень с низшей отметкой и уровень с высшей отметкой. </para>
        /// <para> Певый в списке - с низшей отметой, второй - с высшей отметкой </para>
        /// </summary>
        /// <param name="levels"></param>
        /// <returns></returns>
        public List<Level> GetLevelBounds(List<Level> levels)
        {
            if (levels == null || levels.Count == 0)
            {
                return [];
            }

            // Не задаём начальное значение maxElevation = 0, тк список из одних подвальных уровней - 3.0, -6.0 вернёт неверный результат.
            // Вместо этого точкой отсчёта всегда берётся первый элемент списка levels[0].
            Level highestLevel = levels[0];
            Level lowestLevel = levels[0];

            double maxElevation = highestLevel.Elevation;
            double minElevation = maxElevation;

            // Если в levels только один элемент, цикл не выполнится,
            // и в highestLevel, и в lowestLevel попадёт этот единственный уровень — что логически верно.
            for (int i = 1; i < levels.Count; i++)
            {
                Level currentLevel = levels[i];
                double currentElevation = currentLevel.Elevation;

                if (currentElevation > maxElevation)
                {
                    maxElevation = currentElevation;
                    highestLevel = currentLevel;
                }
                // если текущий уровень уже оказался выше максимального, проверять, не ниже ли он минимального, бессмысленно
                // — это экономит одну операцию сравнения на каждой итерации.
                else if (currentElevation < minElevation) 
                {
                    minElevation = currentElevation;
                    lowestLevel = currentLevel;
                }
            }

            return [lowestLevel, highestLevel];
        }


        /// <summary>
        /// <para> Возвращает список LevelInfo уровней находящихся между самым нижним и самым верхним уровнями в списке levels,  </para>
        /// <para> включая самый нижний и самый верхний.  </para>
        /// <para> List LevelInfo - отсортированный список по возрастанию высотной отметки уровней.  </para>
        /// </summary>
        /// <param name="levels"></param>
        /// <param name="sortedLevels"></param>
        /// <returns></returns>
        public List<LevelInfo> GetLevelRange(List<Level> levels, List<LevelInfo> sortedLevels)
        {
            if (levels == null || levels.Count == 0 || sortedLevels == null || sortedLevels.Count == 0)
            {
                return [];
            }

            // Чтобы мгновенно находить позицию любого Level в отсортированном списке,
            // перед основным циклом по элементам лучше один раз построить словарь ElementId->индекс
            Dictionary<ElementId, int> levelIndexMap = new(sortedLevels.Count);
            for (int i = 0; i < sortedLevels.Count; i++)
            {
                levelIndexMap[sortedLevels[i].Id] = i;
            }


            int minIndex = levelIndexMap[levels[0].Id];
            int maxIndex = minIndex;

            // Если в levelsОдин уровень, то minIndex будет равен maxIndex, count станет 1, и метод вернёт список из одного элемента
            for (int i = 1; i < levels.Count; i++)
            {
                int currentIndex = levelIndexMap[levels[i].Id];

                if (currentIndex < minIndex)
                {
                    minIndex = currentIndex;
                }
                else if (currentIndex > maxIndex)
                {
                    maxIndex = currentIndex;
                }
            }

            int count = maxIndex - minIndex + 1;
            List<LevelInfo> result = new(count);

            // цикл идёт с условием i <= maxIndex, поэтому и самый нижний, и самый верхний LevelInfo попадают в результат
            for (int i = minIndex; i <= maxIndex; i++)
            {
                result.Add(sortedLevels[i]);
            }

            return result;
        }


        /// <summary>
        /// Добавляет в исходный список уровень и возвращает список содержащий уникальные уровни
        /// </summary>
        /// <param name="levels"></param>
        /// <param name="oneLevel"></param>
        /// <returns></returns>
        public List<Level> UnionUniqueLevels(List<Level> levels, Level oneLevel)
        {
            HashSet<ElementId> seenLevelIds = [];
            List<Level> newUniqueLevels = [];

            foreach (Level level in levels)
            {
                if (seenLevelIds.Add(level.Id))
                {
                    newUniqueLevels.Add(level);
                }
            }

            if (seenLevelIds.Add(oneLevel.Id))
            {
                newUniqueLevels.Add(oneLevel);
            }

            return newUniqueLevels;
        }
    }
}
