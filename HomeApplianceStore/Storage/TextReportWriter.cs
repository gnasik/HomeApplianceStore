using System.Text;
using HomeApplianceStore.Constants;

namespace HomeApplianceStore.Storage;

// Сохранение результатов в текстовый файл в папке Reports
public static class TextReportWriter
{
   
    public static string Save(string filePrefix, string heading, List<string> lines)
    {
        Directory.CreateDirectory(AppSettings.ReportsFolder);

        string fileName = $"{filePrefix}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
        string path = Path.Combine(AppSettings.ReportsFolder, fileName);

        // UTF-8 с меткой BOM: Блокнот открывает русский текст правильно
        using var writer = new StreamWriter(path, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        writer.WriteLine(heading);
        writer.WriteLine();
        foreach (string line in lines)
        {
            writer.WriteLine(line);
        }

        return Path.GetFullPath(path);
    }
}