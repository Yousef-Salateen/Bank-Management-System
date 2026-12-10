namespace Bank_Management_System.Core.Interfaces
{
    public interface ILogger<T>
    {
        void Log(T entry);
        List<T> ReadHistoryOf(string id);
    }
}
