namespace Bank_Management_System.DataAccess.Loggers.Interfaces
{
    public interface ILogger<T>
    {
        void Log(T entry);
        List<T> ReadHistoryOf(string id);
    }
}
