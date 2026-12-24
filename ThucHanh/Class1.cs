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

            if (doc.IsFamilyDocument)
            {
                TaskDialog.Show("Thông báo", "Hãy mở file project (.rvt), không phải file Family.");
                return Result.Failed;
            }

            // File Shared Parameter lưu trong Documents (ổ D có thể không tồn tại)
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "RevitAPI_Temp");
            Directory.CreateDirectory(folder);
            string paramFile = Path.Combine(folder, "ShareParameter.txt");

            if (!File.Exists(paramFile))
            {
                using (File.Create(paramFile)) { }
            }

            using (Transaction trans = new Transaction(doc, "instance binding"))
            {
                trans.Start();

                doc.Application.SharedParametersFilename = paramFile;
                DefinitionFile? defFile = doc.Application.OpenSharedParameterFile();
                if (defFile == null)
                {
                    trans.RollBack();
                    TaskDialog.Show("Lỗi", "Không mở được file Shared Parameter.");
                    return Result.Failed;
                }

                bool bindResult = SetNewParameterToTypeWall(uidoc.Application, defFile);
                trans.Commit();

                if (bindResult)
                    TaskDialog.Show("Revit", "Đã thêm tham số \"Note\" cho Tường (Instance binding) thành công!");
                else
                    TaskDialog.Show("Revit", "Không thêm được tham số \"Note\". Có thể project đã có tham số này rồi.");
            }

            return Result.Succeeded;
        }

        public bool SetNewParameterToTypeWall(UIApplication app, DefinitionFile myDefinitionFile)
        {
            // Lấy nhóm nếu đã có, chưa có thì tạo mới
            DefinitionGroup myGroup = myDefinitionFile.Groups.get_Item("Revit API Course")
                                      ?? myDefinitionFile.Groups.Create("Revit API Course");

            // Lấy định nghĩa nếu đã có, chưa có thì tạo mới
            Definition? myDefinition = myGroup.Definitions.get_Item("Note");
            if (myDefinition == null)
            {
                ExternalDefinitionCreationOptions option =
                    new ExternalDefinitionCreationOptions("Note", SpecTypeId.String.Text);
                myDefinition = myGroup.Definitions.Create(option);
            }

            // Category Tường
            CategorySet myCategories = app.Application.Create.NewCategorySet();
            Category myCategory = Category.GetCategory(app.ActiveUIDocument.Document, BuiltInCategory.OST_Walls);
            myCategories.Insert(myCategory);

            InstanceBinding instanceBinding = app.Application.Create.NewInstanceBinding(myCategories);
            BindingMap bindingMap = app.ActiveUIDocument.Document.ParameterBindings;

            return bindingMap.Insert(myDefinition, instanceBinding, GroupTypeId.Text);
        }
    }
}