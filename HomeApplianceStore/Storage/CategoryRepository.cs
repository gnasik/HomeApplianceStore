using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;

namespace HomeApplianceStore.Storage;

// Файл категорий: код + название
public class CategoryRepository : DirectAccessRepository<Category>
{
    public CategoryRepository() : base(AppSettings.CategoriesFile) { }

    protected override int RecordSize =>
        AppSettings.IntSize + FixedText.ByteSize(AppSettings.CategoryNameLength);

    protected override void WriteRecord(BinaryWriter writer, Category item)
    {
        writer.Write(item.Code);
        FixedText.Write(writer, item.Name, AppSettings.CategoryNameLength);
    }

    protected override Category ReadRecord(BinaryReader reader)
    {
        return new Category
        {
            Code = reader.ReadInt32(),
            Name = FixedText.Read(reader, AppSettings.CategoryNameLength)
        };
    }
}
