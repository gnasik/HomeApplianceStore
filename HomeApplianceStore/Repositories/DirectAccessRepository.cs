using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;
using HomeApplianceStore.Storage;

namespace HomeApplianceStore.Repositories;

// Базовый класс для файлов прямого доступа

public abstract class DirectAccessRepository<T>
{
    private readonly string _filePath;

    protected DirectAccessRepository(string fileName)
    {
        _filePath = Path.Combine(AppSettings.DataFolder, fileName);
    }

    protected abstract int RecordSize { get; }
    protected abstract T ReadRecord(BinaryReader reader);
    protected abstract void WriteRecord(BinaryWriter writer, T item);

    // Читает все записи файла в список
    public List<T> LoadAll()
    {
        var items = new List<T>();
        if (!File.Exists(_filePath))
        {
            return items;
        }

        using var stream = new FileStream(_filePath, FileMode.Open, FileAccess.Read);
        using var reader = new BinaryReader(stream);
        int count = (int)(stream.Length / RecordSize);

        for (int number = 0; number < count; number++)
        {
            stream.Seek((long)number * RecordSize, SeekOrigin.Begin);
            items.Add(ReadRecord(reader));
        }
        return items;
    }

    // Записывает список в файл, каждая запись на своём месте
    public void SaveAll(List<T> items)
    {
        Directory.CreateDirectory(AppSettings.DataFolder);
        using var stream = new FileStream(_filePath, FileMode.Create, FileAccess.Write);
        using var writer = new BinaryWriter(stream);

        for (int number = 0; number < items.Count; number++)
        {
            stream.Seek((long)number * RecordSize, SeekOrigin.Begin);
            WriteRecord(writer, items[number]);
            writer.Flush();
        }
    }
}
