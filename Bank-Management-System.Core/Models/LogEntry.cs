namespace Bank_Management_System.Core.Models
{
    public abstract class LogEntry
    {
        public DateTime TimeStamp { get; }
        public bool IsSuccessful { get; }

        protected LogEntry(bool isSuccessful)
        {
            TimeStamp    = DateTime.UtcNow;
            IsSuccessful = isSuccessful;
        }

        protected LogEntry(DateTime timeStamp, bool isSuccessful)
        {
            TimeStamp = timeStamp;
            IsSuccessful = isSuccessful;
        }
    }
}
