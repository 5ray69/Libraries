using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Electrical;
using Libraries.ElectricsLib.UserWarningElectricsLib;
using Libraries.ErrorModelLib;
using Libraries.LocationLib;
using Libraries.LocationLib.UserWarningLocationLib;

namespace Libraries.ElectricsLib
{
    /// <summary>
    /// Панель цепи
    /// </summary>
    /// <param name="doc"></param>
    /// <param name="errorModel"></param>
    /// <param name="locationAnyObject"></param>
    public class PanelCircuit(Document doc, ErrorModel errorModel, LocationAnyObject locationAnyObject)
    {
        private readonly Document _doc = doc;
        private readonly ErrorModel _errorModel = errorModel;
        private readonly LocationAnyObject _locationAnyObject = locationAnyObject;



        /// <summary>
        /// <para> Возвращает список XYZ точек размещения нагрузок цепи. </para>
        /// <para> Для линейных нагрузок (Curve) берется средняя точка линии. </para>
        /// </summary>
        /// <param name="electricalSystem"></param>
        /// <returns></returns>
        public XYZ GetLocationXyzPanel(ElectricalSystem electricalSystem)
        {
            XYZ xYZ = null;

            if (electricalSystem == null)
                return null;

            FamilyInstance baseEquipment = electricalSystem.BaseEquipment;

            if (baseEquipment == null)
            {
                // цепь не подключена "код завершил работу" с предупреждением пользователю
                _errorModel.UserWarning(new NoConnectCircuit().MessageForUser(electricalSystem));
                return null;
            }

            object objectPanel = _locationAnyObject.GetSpatialElementOrLocationXyzOrLine(baseEquipment);

            if (objectPanel == null)
            {
                // Не найдена точка резмещения панели, показываем сообщение пользователю и завершаем код
                _errorModel.UserWarning(new NoContainLocation().MessageForUser(baseEquipment));
                return null;
            }

            if (objectPanel is XYZ point)
            {
                xYZ = point;
            }
            else if (objectPanel is Curve curve)
            {
                // Для линейных нагрузок (например, линейных светильников) берем середину кривой
                xYZ = curve.Evaluate(0.5, true);
            }

            return xYZ;
        }
    }
}
