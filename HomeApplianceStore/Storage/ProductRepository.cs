using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;

namespace HomeApplianceStore.Storage;

// Файл товаров: код, код категории, название
public class ProductRepository : DirectAccessRepository<Product>
{
    public ProductRepository() : base(AppSettings.ProductsFile) { }

    protected override int RecordSize =>
        AppSettings.IntSize * 2 + FixedText.ByteSize(AppSettings.ProductNameLength);

    protected override void WriteRecord(BinaryWriter writer, Product item)
    {
        writer.Write(item.Code);
        writer.Write(item.CategoryCode);
        FixedText.Write(writer, item.Name, AppSettings.ProductNameLength);
    }

    protected override Product ReadRecord(BinaryReader reader)
    {
        return new Product
        {
            Code = reader.ReadInt32(),
            CategoryCode = reader.ReadInt32(),
            Name = FixedText.Read(reader, AppSettings.ProductNameLength)
        };
    }
}
