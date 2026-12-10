namespace Bank_Management_System.DataAccess.Loggers.Interfaces
{
    public interface ILogger<T>
    {
        void Log(T entry);
        IReadOnlyList<T> ReadHistoryOf(string id);
        IReadOnlyList<T> ReadAll();
    }
}
