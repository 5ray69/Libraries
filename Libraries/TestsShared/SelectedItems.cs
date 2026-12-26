using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace TextTopBottomLevels.TestProject
{
    /// <summary>
    /// Класс для получения выделенных элементов в Revit
    /// </summary>
    /// <param name="doc"></param>
    /// <param name="uiDoc"></param>
    public class SelectedItems(Document doc, UIDocument uiDoc)
    {
        private readonly UIDocument _uiDoc = uiDoc;
        private readonly Document _doc = doc;


        /// <summary>
        /// Возвращает один выделенный элемент в документе Revit
        /// </summary>
        public Element GetSingleElement()
        {
            ICollection<ElementId> selectedIds = _uiDoc.Selection.GetElementIds();

            if (selectedIds == null || selectedIds.Count == 0)
            {
                TaskDialog.Show("Предупреждение", "Ни один элемент не выделен. Выделите элемент и запустите код снова.");
                return null;
            }

            ElementId firstId = null;
            foreach (ElementId id in selectedIds)
            {
                firstId = id;
                break;
            }

            if (firstId == null || firstId == ElementId.InvalidElementId)
            {
                TaskDialog.Show("Ошибка", "Не удалось получить корректный Id выделенного элемента.");
                return null;
            }

            Element element = _doc.GetElement(firstId);
            if (element == null)
            {
                TaskDialog.Show("Ошибка", "Элемент с указанным Id не найден в документе.");
                return null;
            }

            return element;
        }

        /// <summary>
        /// Возвращает список всех выделенных элементов в документе Revit
        /// </summary>
        public List<Element> GetSelectedElements()
        {
            List<Element> elements = new List<Element>();

            ICollection<ElementId> selectedIds = _uiDoc.Selection.GetElementIds();

            if (selectedIds == null || selectedIds.Count == 0)
            {
                TaskDialog.Show("Предупреждение", "Ни один элемент не выделен. Выделите элементы и запустите код снова.");
                return elements;
            }

            foreach (ElementId id in selectedIds)
            {
                if (id == null || id == ElementId.InvalidElementId)
                {
                    TaskDialog.Show("Ошибка", "Не удалось получить Id одного из выделенных элементов.");
                    continue;
                }

                Element element = _doc.GetElement(id);
                if (element != null)
                {
                    elements.Add(element);
                }
            }

            if (elements.Count == 0)
            {
                TaskDialog.Show("Ошибка", "Не удалось получить ни одного элемента по выделенным Id.");
            }

            return elements;
        }
    }
}

//Element element = new SelectedItems(doc, uiDoc).GetSingleElement();
//if (element is ElectricalSystem electricalSystem)
//{
//}
