using System;
using System.Collections.Generic;
using System.Linq;
using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;
using HomeApplianceStore.Storage;

namespace HomeApplianceStore.Services
{
    /// <summary>
    /// Готовит строки отчётов
    /// </summary>
    public static class ReportBuilder
    {
        private const int NumberWidth = 6;
        private const int DateWidth = 12;
        private const int CategoryWidth = 20;
        private const int ProductWidth = 30;
        private const int BuyerWidth = 40;
        private const int CountWidth = 16;
        private const int SumWidth = 16;
        private const int IndentWidth = 2;
        private const int MonthlyNameWidth = 40;

        private const int PurchaseLineWidth = NumberWidth + DateWidth + CategoryWidth + ProductWidth + SumWidth;
        private const int SummaryLineWidth = NumberWidth + BuyerWidth + CountWidth + SumWidth;
        private const int MonthlyLineWidth = IndentWidth + MonthlyNameWidth + CountWidth + SumWidth;

        // Отчёт 1

        /// <summary>
        /// Покупки по каждому покупателю: покупатели по ФИО, покупки внутри по дате
        /// </summary>
        public static List<string> BuyerPurchases(DataStore store)
        {
            List<string> lines = new List<string>();

            if (store.Sales.Count == 0)
            {
                lines.Add("Продаж пока нет.");
                return lines;
            }

            var buyers = store.Sales
                .GroupBy(sale => sale.BuyerName)
                .OrderBy(group => group.Key, StringComparer.CurrentCultureIgnoreCase);

            foreach (var buyerGroup in buyers)
            {
                lines.AddRange(BuyerBlock(buyerGroup.Key, buyerGroup.ToList(), store));
                lines.Add(string.Empty);
            }

            return lines;
        }

        /// <summary>
        /// Блок одного покупателя: заголовок, таблица покупок и итог
        /// </summary>
        private static List<string> BuyerBlock(string buyerName, List<Sale> sales, DataStore store)
        {
            List<string> block = new List<string>();
            block.Add("Покупатель: " + buyerName);
            block.Add(PurchaseHeaderLine());
            block.Add(new string('-', PurchaseLineWidth));

            List<Sale> ordered = sales
                .OrderBy(sale => sale.SaleDate)
                .ThenBy(sale => sale.Number)
                .ToList();

            decimal buyerTotal = 0;
            foreach (Sale sale in ordered)
            {
                block.Add(PurchaseLine(sale, store));
                buyerTotal += PriceCalculator.CalculateTotal(sale);
            }

            block.Add(new string('-', PurchaseLineWidth));
            block.Add($"Покупок: {ordered.Count}. Итого: {buyerTotal:N2}");
            return block;
        }

        private static string PurchaseHeaderLine()
        {
            return "№".PadRight(NumberWidth)
                 + "Дата".PadRight(DateWidth)
                 + "Категория".PadRight(CategoryWidth)
                 + "Товар".PadRight(ProductWidth)
                 + "Стоимость".PadLeft(SumWidth);
        }

        private static string PurchaseLine(Sale sale, DataStore store)
        {
            string number = sale.Number.ToString().PadRight(NumberWidth);
            string date = sale.SaleDate.ToString(AppSettings.DateFormat).PadRight(DateWidth);
            string category = Fit(store.GetCategoryName(sale.CategoryCode), CategoryWidth).PadRight(CategoryWidth);
            string product = Fit(store.GetProductName(sale.ProductCode), ProductWidth).PadRight(ProductWidth);
            string sum = PriceCalculator.CalculateTotal(sale).ToString("N2").PadLeft(SumWidth);

            return number + date + category + product + sum;
        }

        // Отчёт 2

        /// <summary>
        /// Сводная ведомость: по каждому покупателю количество товаров и общая сумма
        /// </summary>
        public static List<string> BuyerSummary(DataStore store)
        {
            List<string> lines = new List<string>();

            if (store.Sales.Count == 0)
            {
                lines.Add("Продаж пока нет.");
                return lines;
            }

            lines.Add("№".PadRight(NumberWidth)
                    + "ФИО покупателя".PadRight(BuyerWidth)
                    + "Кол-во товаров".PadLeft(CountWidth)
                    + "Общая сумма".PadLeft(SumWidth));
            lines.Add(new string('-', SummaryLineWidth));

            var buyers = store.Sales
                .GroupBy(sale => sale.BuyerName)
                .OrderBy(group => group.Key, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            decimal grandTotal = 0;
            int grandCount = 0;
            int index = 1;

            foreach (var buyerGroup in buyers)
            {
                List<Sale> sales = buyerGroup.ToList();
                decimal buyerTotal = sales.Sum(sale => PriceCalculator.CalculateTotal(sale));

                lines.Add(index.ToString().PadRight(NumberWidth)
                        + Fit(buyerGroup.Key, BuyerWidth).PadRight(BuyerWidth)
                        + sales.Count.ToString().PadLeft(CountWidth)
                        + buyerTotal.ToString("N2").PadLeft(SumWidth));

                grandTotal += buyerTotal;
                grandCount += sales.Count;
                index++;
            }

            lines.Add(new string('-', SummaryLineWidth));
            lines.Add("Итого".PadRight(NumberWidth + BuyerWidth)
                    + grandCount.ToString().PadLeft(CountWidth)
                    + grandTotal.ToString("N2").PadLeft(SumWidth));

            return lines;
        }

        // Отчёт 3

        /// <summary>
        /// Продажи по месяцам, внутри месяца по категориям и товарам, с промежуточными итогами (Σ) и общим итогом
        /// </summary>
        public static List<string> MonthlyByCategoryAndProduct(DataStore store)
        {
            List<string> lines = new List<string>();

            if (store.Sales.Count == 0)
            {
                lines.Add("Продаж пока нет.");
                return lines;
            }

            var months = store.Sales
                .GroupBy(sale => new DateTime(sale.SaleDate.Year, sale.SaleDate.Month, 1))
                .OrderBy(group => group.Key)
                .ToList();

            decimal periodTotal = 0;
            foreach (var monthGroup in months)
            {
                lines.AddRange(MonthBlock(monthGroup.Key, monthGroup.ToList(), store));
                lines.Add(string.Empty);
                periodTotal += monthGroup.Sum(sale => PriceCalculator.CalculateTotal(sale));
            }

            lines.Add(new string('=', MonthlyLineWidth));
            lines.Add($"ОБЩИЙ ИТОГ ПРОДАЖ ЗА ВЕСЬ ПЕРИОД: {periodTotal:N2}");
            return lines;
        }

        /// <summary>
        /// Блок одного месяца: категории, товары внутри категорий, итоги категорий и месяца
        /// </summary>
        private static List<string> MonthBlock(DateTime monthStart, List<Sale> sales, DataStore store)
        {
            List<string> block = new List<string>();
            string monthText = monthStart.ToString("MM.yyyy");

            block.Add("Месяц: " + monthText);
            block.Add(MonthlyHeaderLine());
            block.Add(new string('-', MonthlyLineWidth));

            decimal monthTotal = 0;
            var categories = sales
                .GroupBy(sale => sale.CategoryCode)
                .OrderBy(group => store.GetCategoryName(group.Key), StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            foreach (var categoryGroup in categories)
            {
                string categoryName = store.GetCategoryName(categoryGroup.Key);
                block.Add("Категория: " + categoryName);

                decimal categoryTotal = 0;
                var products = categoryGroup
                    .GroupBy(sale => sale.ProductCode)
                    .OrderBy(group => store.GetProductName(group.Key), StringComparer.CurrentCultureIgnoreCase)
                    .ToList();

                foreach (var productGroup in products)
                {
                    List<Sale> items = productGroup.ToList();
                    decimal productTotal = items.Sum(sale => PriceCalculator.CalculateTotal(sale));
                    block.Add(ProductLine(store.GetProductName(productGroup.Key), items.Count, productTotal));
                    categoryTotal += productTotal;
                }

                block.Add(new string(' ', IndentWidth) + $"Σ по категории: {categoryTotal:N2}");
                monthTotal += categoryTotal;
            }

            block.Add(new string('=', MonthlyLineWidth));
            block.Add($"Σ за {monthText}: {monthTotal:N2}");
            return block;
        }

        private static string MonthlyHeaderLine()
        {
            return new string(' ', IndentWidth)
                 + "Товар".PadRight(MonthlyNameWidth)
                 + "Количество".PadLeft(CountWidth)
                 + "Сумма".PadLeft(SumWidth);
        }

        private static string ProductLine(string name, int count, decimal sum)
        {
            return new string(' ', IndentWidth)
                 + Fit(name, MonthlyNameWidth).PadRight(MonthlyNameWidth)
                 + count.ToString().PadLeft(CountWidth)
                 + sum.ToString("N2").PadLeft(SumWidth);
        }

        // Общее

        /// <summary>
        /// Обрезает длинный текст, чтобы таблица не сползала
        /// </summary>
        private static string Fit(string text, int width)
        {
            return text.Length <= width ? text : text.Substring(0, width - 1) + "…";
        }
    }
}