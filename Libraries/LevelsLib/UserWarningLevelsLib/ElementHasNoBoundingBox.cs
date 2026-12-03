using Autodesk.Revit.DB;

namespace Libraries.LevelsLib.UserWarningLevelsLib
{
    /// <summary>
    /// У элемента нет баундингбокса
    /// </summary>
    public class ElementHasNoBoundingBox
    {
        /// <summary>
        /// Сообщение пользователю
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public string MessageForUser(Element element)
        {
            string message = $@"
У элемента с именем:
{element.Name}

Id этого элемента: {element.Id}

нет BoundingBox.
";

            return message;
        }
    }
}
