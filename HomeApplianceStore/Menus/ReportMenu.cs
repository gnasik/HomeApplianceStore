using System;
using System.Collections.Generic;
using HomeApplianceStore.Services;
using HomeApplianceStore.Storage;
using HomeApplianceStore.UI;

namespace HomeApplianceStore.Menus
{
    /// <summary>
    /// меню отчётов, каждый отчёт выводится на экран и может быть сохранён в файл
    /// </summary>
    public class ReportMenu : ConsoleMenu
    {
        private const string BuyerPurchasesPrefix = "report_buyers";
        private const string BuyerSummaryPrefix = "report_summary";
        private const string MonthlyPrefix = "report_monthly";

        private readonly DataStore store;

        public ReportMenu(DataStore store) : base("=== Отчёты ===", "Назад")
        {
            this.store = store;
            AddItem(1, "Покупки по покупателям", ShowBuyerPurchases);
            AddItem(2, "Сводная ведомость по покупателям", ShowBuyerSummary);
            AddItem(3, "Помесячный отчёт по категориям и товарам", ShowMonthlyReport);
        }

        private void ShowBuyerPurchases()
        {
            ShowReport("Покупки по покупателям", BuyerPurchasesPrefix,
                ReportBuilder.BuyerPurchases(store));
        }

        private void ShowBuyerSummary()
        {
            ShowReport("Сводная ведомость по покупателям", BuyerSummaryPrefix,
                ReportBuilder.BuyerSummary(store));
        }

        private void ShowMonthlyReport()
        {
            ShowReport("Помесячный отчёт по категориям и товарам", MonthlyPrefix,
                ReportBuilder.MonthlyByCategoryAndProduct(store));
        }

        /// <summary>
        /// Выводит отчёт на экран и по желанию сохраняет его в текстовый файл
        /// </summary>
        private static void ShowReport(string title, string filePrefix, List<string> lines)
        {
            Console.WriteLine();
            Console.WriteLine(title);
            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }
            Console.WriteLine();

            if (ConsoleInput.Confirm("Сохранить отчёт в текстовый файл?"))
            {
                string path = TextReportWriter.Save(filePrefix, title, lines);
                Console.WriteLine("Файл сохранён: " + path);
            }

            Console.WriteLine("Нажмите Enter, чтобы вернуться в меню...");
            Console.ReadLine();
        }
    }
}