using Bank_Management_System.Core.Models;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.BusinessLogic.Managers.Interfaces
{
    public interface ITransactionManager
    {
        TransactionResult Deposit(Session session, string accountId, decimal amount);
        TransactionResult Withdraw(Session session, string accountId, decimal amount);
        TransactionResult Transfer(Session session, string accountId, decimal amount, string targetAccountId);
        IReadOnlyList<TransactionLogEntry> GetHistoryFor(string accountId);
        IReadOnlyList<TransactionLogEntry> GetHistoryBy(string personId);
    }
}
