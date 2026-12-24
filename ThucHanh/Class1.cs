using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Text;

namespace ThucHanh
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();

            if (ids.Count == 0)
            {
                TaskDialog.Show("Thông báo", "Hãy chọn ít nhất một bức tường trước khi chạy lệnh.");
                return Result.Cancelled;
            }

            foreach (ElementId elemId in ids)
            {
                Element elem = doc.GetElement(elemId);
                if (elem is Wall wall)
                {
                    GetFacesAndEdges(wall);
                }
            }
            return Result.Succeeded;
        }

        private void GetFacesAndEdges(Wall wall)
        {
            // Dùng thiết lập mặc định cho mức chi tiết hình học
            Options opt = new Options();

            // Lấy các đối tượng hình học của tường (solid, face, line...)
            GeometryElement geomElem = wall.get_Geometry(opt);
            foreach (GeometryObject geomObj in geomElem)
            {
                if (geomObj is Solid geomSolid)
                {
                    // Mỗi solid gồm các mặt và cạnh, ta đếm số lượng
                    int faces = 0;
                    int edges = 0;
                    foreach (Face geomFace in geomSolid.Faces)
                    {
                        faces++;
                    }
                    foreach (Edge geomEdge in geomSolid.Edges)
                    {
                        edges++;
                    }

                    StringBuilder sb = new StringBuilder();
                    sb.Append("Bức tường này gồm có ").Append(edges).Append(" cạnh và ").Append(faces).Append(" mặt");
                    TaskDialog.Show("Revit", sb.ToString());
                }
            }
        }
    }
}