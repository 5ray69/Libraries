using Autodesk.Revit.DB;

namespace Libraries.LevelsLib.UserWarningLevelsLib
{
    /// <summary>
    /// У элемента не найден уровень
    /// </summary>
    public class ElementHasNoLevel(Document doc)
    {
        private readonly Document _doc = doc;

        /// <summary>
        /// Сообщение пользователю
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public string MessageForUser(Element element)
        {
            // Имя элемента
            string elementName = string.IsNullOrEmpty(element.Name) ? "У элемента нет имени" : element.Name;

            // Категория
            string categoryName = element.Category?.Name ?? "У элемента нет категории";

            // Тип семейства
            ElementId typeId = element.GetTypeId();
            ElementType elementType = typeId != ElementId.InvalidElementId
                                                                ? _doc.GetElement(typeId) as ElementType
                                                                : null;

            string typeName = elementType?.Name ?? "У элемента нет имени типа";
            
            // Имя семейства
            string familyName = elementType?.FamilyName;

            if (string.IsNullOrEmpty(familyName))
            {
                familyName = element is FamilyInstance fi? fi.Symbol?.FamilyName : null;
            }

            familyName ??= "У элемента нет имени семейства";

            string message = $@"
У элемента
категории:
{categoryName}

семейства:
{familyName}

с именем типа:
{typeName}

с именем элемента:
{elementName}

Id этого элемента:
{element.Id}

не найден уровень.
";

            return message;
        }
    }
}


