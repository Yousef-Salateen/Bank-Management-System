using Bank_Management_System.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bank_Management_System.Core.Interfaces
{
    public interface ITransactionLogger
    {
        void Log(TransactionLogEntry entry);
        IReadOnlyList<TransactionLogEntry> ReadAll();
        IReadOnlyList<TransactionLogEntry> ReadByPerson(string personId);
        IReadOnlyList<TransactionLogEntry> ReadByAccount(string accountId);
    }
}
