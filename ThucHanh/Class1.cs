using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace ThucHanh
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            message = "Please check the highlighted elements";
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();
            Document doc = uidoc.Document;

            foreach (ElementId elemId in ids)
            {
                Element elem = doc.GetElement(elemId);
                if (elem is Wall)
                {
                    elements.Insert(elem);
                }
            }
            return Result.Failed;
        }
    }
}