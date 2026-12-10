using Bank_Management_System.Core.Models;

namespace Bank_Management_System.DataAccess.Loggers.Interfaces
{
    public interface ITransactionLogger
    {
        void Log(TransactionLogEntry entry);
        IReadOnlyList<TransactionLogEntry> ReadAll();
        IReadOnlyList<TransactionLogEntry> ReadByPerson(string personId);
        IReadOnlyList<TransactionLogEntry> ReadByAccount(string accountId);
    }
}
