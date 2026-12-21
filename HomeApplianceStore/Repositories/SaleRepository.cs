using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;
using HomeApplianceStore.Storage;

namespace HomeApplianceStore.Repositories;

// Файл продаж
public class SaleRepository : DirectAccessRepository<Sale>
{
    public const string SalesFile = "sales.dat";
    public SaleRepository() : base(SalesFile) { }

    protected override int RecordSize =>
        AppSettings.IntSize * 3                    // номер, код категории, код товара
        + sizeof(long)                     // дата
        + sizeof(decimal) * 4              // цена, установка, гарантия, скидка
        + FixedText.ByteSize(AppSettings.BuyerNameLength);

    protected override void WriteRecord(BinaryWriter writer, Sale item)
    {
        writer.Write(item.Number);
        writer.Write(item.SaleDate.Ticks);
        writer.Write(item.CategoryCode);
        writer.Write(item.ProductCode);
        writer.Write(item.Price);
        writer.Write(item.InstallationPrice);
        writer.Write(item.WarrantyPrice);
        writer.Write(item.DiscountPercent);
        FixedText.Write(writer, item.BuyerName, AppSettings.BuyerNameLength);
    }


    protected override Sale ReadRecord(BinaryReader reader)
    {
        int number = reader.ReadInt32();
        DateTime saleDate = new DateTime(reader.ReadInt64());
        int categoryCode = reader.ReadInt32();
        int productCode = reader.ReadInt32();
        decimal price = reader.ReadDecimal();
        decimal installationPrice = reader.ReadDecimal();
        decimal warrantyPrice = reader.ReadDecimal();
        decimal discountPercent = reader.ReadDecimal();
        string buyerName = FixedText.Read(reader, AppSettings.BuyerNameLength);

        return new Sale(number, saleDate, categoryCode, productCode,
                        price, installationPrice, warrantyPrice, buyerName, discountPercent);
    }
}
