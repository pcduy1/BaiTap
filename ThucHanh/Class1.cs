using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace ThucHanh
﻿using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Text;

namespace ThucHanh
﻿using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
namespace BaiTap
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            ElementCategoryFilter filter = new ElementCategoryFilter(BuiltInCategory.OST_StructuralFraming);

            IList<Element> wallList = collector.WherePasses(filter).WhereElementIsNotElementType().ToElements();

            StringBuilder sb = new StringBuilder();
            foreach (Element wall in wallList)
            {
                sb.AppendLine(wall.Name + "::" + wall.Id);
                foreach (Parameter para in wall.Parameters)
                {
                    sb.Append(this.getParameterInfomation(para, doc, ":"));
                    sb.AppendLine();
                }
                sb.AppendLine();
            }
            TaskDialog.Show("Revit", sb.ToString());
            return Result.Succeeded;
        }

        private string getParameterInfomation(Parameter para, Document doc, string seperator)
        {
            string defName = para.Definition.Name;
            switch (para.StorageType)
            {
                case StorageType.Double:
                    return defName + seperator + para.AsValueString();

                case StorageType.ElementId:
                    ElementId id = para.AsElementId();
                    if (id.Value >= 0)
                    {
                        Element? el = doc.GetElement(id);
                        return defName + seperator + (el != null ? el.Name : id.Value.ToString());
                    }
                    else
                    {
                        return defName + seperator + id.Value.ToString();
                    }

                case StorageType.Integer:
                    if (para.Definition.GetDataType() == SpecTypeId.Boolean.YesNo)
                    {
                        return defName + seperator + (para.AsInteger() == 0 ? "False" : "True");
                    }
                    else
                    {
                        return defName + seperator + para.AsInteger().ToString();
                    }

                case StorageType.String:
                    return defName + seperator + para.AsString();

                default:
                    return "unknown parameter";
            }
            XYZ point1 = uidoc.Selection.PickPoint();
            XYZ point2 = uidoc.Selection.PickPoint();
            XYZ point3 = uidoc.Selection.PickPoint();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(point1.ToString());
            sb.AppendLine(point2.ToString());
            sb.AppendLine(point3.ToString());

            TaskDialog.Show("Revit", "Bạn đã lựa chọn các điểm points:\n" + sb.ToString());
            ICollection<ElementId> selectedIds = uidoc.Selection.GetElementIds();
            Autodesk.Revit.UI.TaskDialog.Show("Revit", "Số lượng đối tượng được chọn: " + selectedIds.Count.ToString());
            ICollection<ElementId> selectedWallIds = new List<ElementId>();
            foreach (ElementId id in selectedIds)
            {
                Element elements1 = uidoc.Document.GetElement(id);
                if (elements1 is Wall)
                {
                    selectedWallIds.Add(id);
                }
            }
            // Set the created element set as current select element set.
            uidoc.Selection.SetElementIds(selectedWallIds);
            if (0 != selectedWallIds.Count)
            {
                Autodesk.Revit.UI.TaskDialog.Show("Revit", selectedWallIds.Count.ToString() + " Đối tượng Tường đã được chọn!");
            }
            else
            {
                Autodesk.Revit.UI.TaskDialog.Show("Revit", "Không có đối tượng tường nào được chọn!");
            }
            return Result.Succeeded;
        }
    }
}