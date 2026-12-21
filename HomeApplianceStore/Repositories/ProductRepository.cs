using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;
using HomeApplianceStore.Storage;

namespace HomeApplianceStore.Repositories;

// Файл товаров: код, код категории, название
public class ProductRepository : DirectAccessRepository<Product>
{
    public const string ProductsFile = "products.dat";
    public ProductRepository() : base(ProductsFile) { }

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
        int code = reader.ReadInt32();
        int categoryCode = reader.ReadInt32();
        string name = FixedText.Read(reader, AppSettings.ProductNameLength);
        return new Product(code, name, categoryCode);
    }
}
