namespace StudyTimerApp.Services;

public interface IPersistenceService
{
    void Save<T>(string fileName, T data);
    T? Load<T>(string fileName);
}