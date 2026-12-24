using System.Text;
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
        }
    }
}
