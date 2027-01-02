using Autodesk.Revit.DB;

namespace Libraries.ParametersLib.UserWarningParametersLib
{
    /// <summary>
    /// Параметр не заполнен
    /// </summary>
    /// <param name="doc"></param>
    public class ParameterHasNoValue(Document doc)
    {
        private readonly Document _doc = doc;


        /// <summary>
        /// Сообщение пользователю
        /// </summary>
        /// <param name="element"></param>
        /// <param name="parameterName"></param>
        /// <returns></returns>
        public string MessageForUser(Element element, string parameterName)
        {
            // Имя элемента
            string elementName = string.IsNullOrEmpty(element.Name) ? "у элемента нет имени" : element.Name;

            // Категория
            string categoryName = element.Category?.Name ?? "у элемента нет категории";

            // Тип семейства
            ElementId typeId = element.GetTypeId();
            ElementType elementType = typeId != ElementId.InvalidElementId
                                                                ? _doc.GetElement(typeId) as ElementType
                                                                : null;

            string typeName = elementType?.Name ?? "у элемента нет имени типа";

            // Имя семейства
            string familyName = elementType?.FamilyName;

            if (string.IsNullOrEmpty(familyName))
            {
                familyName = element is FamilyInstance fi ? fi.Symbol?.FamilyName : null;
            }

            familyName ??= "у элемента нет имени семейства";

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

Id этого элемента: {element.Id}

не заполнен параметр:  {parameterName}

Заполните параметр
и запустите код заново.
";

            return message;
        }
    }
}
