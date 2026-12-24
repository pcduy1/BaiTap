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

            // File phải được lưu trước thì mới có đường dẫn
            if (string.IsNullOrEmpty(doc.PathName))
            {
                TaskDialog.Show("Thông báo", "Hãy lưu file Revit trước khi chạy lệnh (cần đường dẫn để lưu Result.txt).");
                return Result.Failed;
            }

            // Result.txt nằm cùng thư mục với file Revit
            string folder = Path.GetDirectoryName(doc.PathName)!;
            string resultPath = Path.Combine(folder, "Result.txt");

            using (StreamWriter sw = new StreamWriter(resultPath))
            {
                sw.WriteLine("BaseConstraint\tVolume\tArea\tLength");
                foreach (ElementId elemId in ids)
                {
                    Element elem = doc.GetElement(elemId);
                    if (elem is Wall wall)
                    {
                        string condition = FindCondition(wall, doc);
                        double volume = FindDouble(wall, "Volume");
                        double area = FindDouble(wall, "Area");
                        double length = FindDouble(wall, "Length");
                        sw.WriteLine(condition + "\t" + volume + "\t" + area + "\t" + length);
                    }
                }
            }

            TaskDialog.Show("Revit", "Đã lưu file dữ liệu của tường thành công:\n" + resultPath);
            return Result.Succeeded;
        }

        private string FindCondition(Element elem, Document doc)
        {
            Parameter? p = elem.LookupParameter("Base Constraint");
            if (p == null) return "";
            Element? level = doc.GetElement(p.AsElementId());
            return level != null ? level.Name : "";
        }

        private double FindDouble(Element elem, string paramName)
        {
            Parameter? p = elem.LookupParameter(paramName);
            return p != null ? p.AsDouble() : 0.0;
        }
    }
}