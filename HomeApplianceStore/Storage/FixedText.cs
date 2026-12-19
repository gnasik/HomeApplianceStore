using System.Text;
using HomeApplianceStore.Constants;

namespace HomeApplianceStore.Storage;

// Текст фиксированной длины: строка всегда занимает одинаковое число байт
public static class FixedText
{
    
    public static int ByteSize(int length) => length * AppSettings.CharSize;

   
    public static void Write(BinaryWriter writer, string text, int length)
    {
        string value = text ?? string.Empty;
        value = value.Length > length ? value[..length] : value.PadRight(length);
        writer.Write(Encoding.Unicode.GetBytes(value));
    }

    
    public static string Read(BinaryReader reader, int length)
    {
        byte[] bytes = reader.ReadBytes(ByteSize(length));
        return Encoding.Unicode.GetString(bytes).TrimEnd();
    }
}