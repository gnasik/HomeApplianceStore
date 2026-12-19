using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;

namespace HomeApplianceStore.Services;

// Формула (Цена + Установка + Гарантия) * (1 - Скидка / 100), с копейками
public static class PriceCalculator
{
    public static decimal CalculateTotal(Sale sale)
    {
        decimal sum = sale.Price + sale.InstallationPrice + sale.WarrantyPrice;
        decimal total = sum * (1 - sale.DiscountPercent / AppSettings.PercentBase);
        return Math.Round(total, AppSettings.MoneyDecimals, MidpointRounding.AwayFromZero);
    }
}