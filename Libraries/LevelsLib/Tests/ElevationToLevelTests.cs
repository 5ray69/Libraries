using Autodesk.Revit.DB;
using Libraries.ErrorModelLib;
using Libraries.LevelsLib.UserWarningLevelsLib;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace Libraries.LevelsLib.Tests
{
    /// <summary>
    /// Выводит результаты методов класса ElevationToLevel в окно
    /// </summary>
    public class ElevationToLevelTests(ErrorModel errorModel)
    {
        private readonly ErrorModel _errorModel = errorModel;

        /// <summary>
        /// возвращает координату Z элемента в виде double, для сравнения отметок элементов с отметками уровней
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public double GetZElement(Element element)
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
            else if (element.Location is LocationPoint locationPoint)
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
                }

                zElement = boundingBox.Min.Z;
            }

            return zElement;
        }

        /// <summary>
        /// Вывод результата метода AboveLevel
        /// </summary>
        /// <param name="level"></param>
        /// <param name="str"></param>
        public void ShowAboveLevel(Level level, string str = "Имя уровня")
        {
            TaskDialog.Show("Имя уровня", $"{str}: {level.Name}");
        }   
    }
}

//Element anyElement = new ElementPicker(uiDoc).PickElement();
//List<LevelInfo> levelInfos = new LevelCollector(doc).GetSortedLevelInfos();
//ElevationToLevelTests elevationToLevelTests = new(errorModel);
//double zElement = elevationToLevelTests.GetZElement(anyElement);
//Level aboveLevel = new ElevationToLevel(errorModel).AboveLevel(zElement, levelInfos);
//elevationToLevelTests.ShowAboveLevel(aboveLevel, "Имя уровня, над которым находится элемент");

