using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;

namespace HomeApplianceStore.Storage;

// Файл продаж
public class SaleRepository : DirectAccessRepository<Sale>
{
    public SaleRepository() : base(AppSettings.SalesFile) { }

    protected override int RecordSize =>
        AppSettings.IntSize * 3                    // номер, код категории, код товара
        + AppSettings.LongSize                     // дата
        + AppSettings.DecimalSize * 4              // цена, установка, гарантия, скидка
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
        return new Sale
        {
            Number = reader.ReadInt32(),
            SaleDate = new DateTime(reader.ReadInt64()),
            CategoryCode = reader.ReadInt32(),
            ProductCode = reader.ReadInt32(),
            Price = reader.ReadDecimal(),
            InstallationPrice = reader.ReadDecimal(),
            WarrantyPrice = reader.ReadDecimal(),
            DiscountPercent = reader.ReadDecimal(),
            BuyerName = FixedText.Read(reader, AppSettings.BuyerNameLength)
        };
    }
}
