using System.Globalization;
using System.Text;
using HomeApplianceStore.Constants;

namespace HomeApplianceStore.UI;


public static class ConsoleInput
{
    public static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return (Console.ReadLine() ?? string.Empty).Trim();
    }

    // Пароль выводится звёздочками
    public static string ReadPassword(string prompt)
    {
        Console.Write(prompt);
        var password = new StringBuilder();

        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);

            if (key.Key == ConsoleKey.Enter)
            {
                break;
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password.Length--;
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
                Console.Write('*');
            }
        }

        Console.WriteLine();
        return password.ToString();
    }

    
    public static bool TryReadInt(string prompt, out int value)
    {
        return int.TryParse(ReadText(prompt), out value);
    }

    
    public static bool TryReadDecimal(string prompt, out decimal value)
    {
        return decimal.TryParse(ReadText(prompt), NumberStyles.Number, CultureInfo.CurrentCulture, out value);
    }

    // Дата в формате дд.мм.гггг
    public static bool TryReadDate(string prompt, out DateTime value)
    {
        return DateTime.TryParseExact(ReadText(prompt), AppSettings.DateFormat,
            CultureInfo.InvariantCulture, DateTimeStyles.None, out value);
    }

    // Вопрос да/нет. Возвращает true только при ответе да или д
    public static bool Confirm(string question)
    {
        string answer = ReadText($"{question} (да/нет): ").ToLowerInvariant();
        return answer is "да" or "д";
    }
}