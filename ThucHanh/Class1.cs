using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace ThucHanh
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();
            Document doc = uidoc.Document;

            if (ids.Count == 0)
            {
                TaskDialog.Show("Thông báo", "Hãy chọn ít nhất một đối tượng trước khi chạy lệnh.");
                return Result.Cancelled;
            }

            List<ElementId> deletedTotal = new List<ElementId>();

            using (Transaction trans = new Transaction(doc, "Delete element"))
            {
                trans.Start();

                foreach (ElementId elemId in ids)
                {
                    // Bỏ qua nếu đối tượng đã bị xóa kèm theo đối tượng trước đó
                    if (doc.GetElement(elemId) == null)
                        continue;

                    ICollection<ElementId> deletedItems = doc.Delete(elemId);
                    foreach (ElementId id in deletedItems)
                    {
                        deletedTotal.Add(id);
                    }
                }

                trans.Commit();
            }

            TaskDialog.Show("Revit",
                "Bạn đã xóa " + deletedTotal.Count + " đối tượng, bao gồm cả đối tượng invisible");
            return Result.Succeeded;
        }
    }
}