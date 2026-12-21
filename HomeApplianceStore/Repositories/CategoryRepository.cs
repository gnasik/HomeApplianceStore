using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;
using HomeApplianceStore.Storage;

namespace HomeApplianceStore.Repositories;

// Файл категорий: код + название
public class CategoryRepository : DirectAccessRepository<Category>
{
    public const string CategoriesFile = "categories.dat";
    public CategoryRepository() : base(CategoriesFile) { }

    protected override int RecordSize =>
        AppSettings.IntSize + FixedText.ByteSize(AppSettings.CategoryNameLength);

    protected override void WriteRecord(BinaryWriter writer, Category item)
    {
        writer.Write(item.Code);
        FixedText.Write(writer, item.Name, AppSettings.CategoryNameLength);
    }

    protected override Category ReadRecord(BinaryReader reader)
    {
        int code = reader.ReadInt32();
        string name = FixedText.Read(reader, AppSettings.CategoryNameLength);
        return new Category(code, name);
    }
}
