using System.IO;
using Newtonsoft.Json;

namespace StudyTimerApp.Services;

public class PersistenceService : IPersistenceService
{
    private readonly string _basePath;

    public PersistenceService()
    {
        _basePath = Path.Combine(
            System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData),
            "StudyTimerApp"
        );

        if (!Directory.Exists(_basePath))
        {
            Directory.CreateDirectory(_basePath);
        }
    }

    public void Save<T>(string fileName, T data)
    {
        string filePath = Path.Combine(_basePath, fileName);
        string json = JsonConvert.SerializeObject(data, Formatting.Indented);
        File.WriteAllText(filePath, json);
    }

    public T? Load<T>(string fileName)
    {
        string filePath = Path.Combine(_basePath, fileName);
        if (!File.Exists(filePath))
        {
            return default;
        }

        string json = File.ReadAllText(filePath);
        return JsonConvert.DeserializeObject<T>(json);
    }
}
