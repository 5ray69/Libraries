using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace Libraries.LevelsLib.Tests
{
    /// <summary>
    /// Класс для интерактивного выбора элементов пользователем в Revit.
    /// Позволяет выбрать либо любой элемент, либо строго ограничить выбор конкретным типом (FamilyInstance, Wall, Level и др.).
    /// </summary>
    public class ElementPicker(UIDocument uiDoc)
    {
        private readonly UIDocument _uiDoc = uiDoc ?? throw new ArgumentNullException(nameof(uiDoc));

        /// <summary>
        /// Выбирает ЛЮБОЙ элемент в модели и возвращает его как базовый тип <see cref="Element"/>.
        /// </summary>
        /// <param name="prompt">Текст подсказки в левом нижнем углу экрана Revit.</param>
        /// <returns>Выбранный элемент или null, если пользователь нажал Esc.</returns>
        public Element PickElement(string prompt = "Выберите элемент")
        {
            // Вызываем универсальный метод, указывая базовый класс Element
            return PickElement<Element>(prompt);
        }

        /// <summary>
        /// Выбирает элемент СТРОГО указанного типа <typeparamref name="T"/> (например: FamilyInstance, Wall, Level).
        /// Элементы других типов подсвечиваться и выбираться не будут.
        /// </summary>
        /// <typeparam name="T">Требуемый класс элемента Revit API.</typeparam>
        /// <param name="prompt">Текст подсказки в левом нижнем углу экрана Revit.</param>
        /// <returns>Объект типа <typeparamref name="T"/> или null, если пользователь нажал Esc.</returns>
        public T PickElement<T>(string prompt = "Выберите элемент") where T : Element  // дженерик
        {
            //Пример использования:
            //ElementPicker picker = new ElementPicker(uiDoc);
            //Element anyElement = picker.PickElement();  // нужен ЛЮБОЙ элемент как базовый тип Element:
            //FamilyInstance instance = picker.PickElement<FamilyInstance>("Выберите экземпляр семейства");  // нужен ТОЛЬКО FamilyInstance (стены, оси и перекрытия курсор просто проигнорирует):
            //Wall wall = picker.PickElement<Wall>("Выберите стену");  // нужна ТОЛЬКО стена (Wall):
            //Level level = picker.PickElement<Level>("Выберите уровень");  // нужен ТОЛЬКО уровень (Level):

            try
            {
                Reference reference;

                // Если нужен любой Element — вызываем стандартный выбор без фильтра (работает быстрее)
                // Проверка typeof(T) == typeof(Element) истинна, поэтому фильтр не создается.
                if (typeof(T) == typeof(Element))
                {
                    reference = _uiDoc.Selection.PickObject(ObjectType.Element, prompt);
                }
                // если нужен конкретный тип (например, FamilyInstance, Wall и тд) — создается фильтр по типу T
                else
                {
                    ISelectionFilter filter = new TypeFilter<T>();
                    reference = _uiDoc.Selection.PickObject(ObjectType.Element, filter, prompt);
                }

                if (reference is null)
                {
                    return null;
                }

                // Получаем элемент из документа и возвращаем его уже в нужном типе T
                return _uiDoc.Document.GetElement(reference) as T;
            }
            catch (OperationCanceledException)
            {
                // Срабатывает, когда пользователь отменяет выбор клавишей Esc
                return null;
            }
        }

        /// <summary>
        /// Внутренний фильтр для Revit: разрешает курсору выбирать только объекты типа T.
        /// </summary>
        private sealed class TypeFilter<T> : ISelectionFilter where T : Element
        {
            //sealed — «запечатанный», запрещает другим классам наследоваться от этого класса.
            //небольшой бонус к производительности: когдаметод AllowElement вызывается тысячи раз в секунду
            //при движении мыши над моделью, это хорошая практика.
            public bool AllowElement(Element elem)
            {
                // Возвращает true, только если элемент под курсором является типом T (или его наследником)
                return elem is T;
            }

            public bool AllowReference(Reference reference, XYZ position)
            {
                return false;
            }
        }
    }
}



///// <summary>
///// Выбор пользователем объекта из среды Ревита
///// </summary>
///// <param name="uiDoc"></param>
//public class PickObjectTest(UIDocument uiDoc)
//{
//    private readonly UIDocument _uiDoc = uiDoc;

//    /// <summary>
//    /// Возвращает тип Element из выбранного пользователем объекта
//    /// </summary>
//    /// <returns></returns>
//    public Element GetElement()
//    {
//        try
//        {
//            Reference reference = _uiDoc.Selection.PickObject(Autodesk.Revit.UI.Selection.ObjectType.Element, "Выберите элемент");
//            if (reference is null)
//            {
//                return null;
//            }

//            Element element = _uiDoc.Document.GetElement(reference);
//            return element;
//        }
//        catch (Autodesk.Revit.Exceptions.OperationCanceledException)
//        {
//            return null;
//        }
//    }


//    /// <summary>
//    /// Возвращает тип FamilyInstance из выбранного пользователем объекта
//    /// </summary>
//    /// <returns></returns>
//    public FamilyInstance GetFamilyInstance()
//    {
//        try
//        {
//            Reference reference = _uiDoc.Selection.PickObject(Autodesk.Revit.UI.Selection.ObjectType.Element, "Выберите элемент");
//            if (reference is null)
//            {
//                return null;
//            }

//            FamilyInstance familyInstance = _uiDoc.Document.GetElement(reference) as FamilyInstance;
//            return familyInstance;
//        }
//        catch (Autodesk.Revit.Exceptions.OperationCanceledException)
//        {
//            return null;
//        }
//    }
//}
