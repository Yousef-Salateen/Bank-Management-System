using Bank_Management_System.Core.Enums;

namespace Bank_Management_System.Core.Models
{
    public class TransactionLogEntry : LogEntry
    {
        public string Type { get; }
        public string CreatorId { get; }
        public string SourceId { get; }
        public string? TargetId { get; }
        public decimal Amount { get; }
        public TransactionErrorCode Code { get; }

        public TransactionLogEntry(Transaction transaction, TransactionResult result)
            : base(result.IsSuccessful)
        {
            Type      = transaction.Type.ToString();
            CreatorId = transaction.CreatorId;
            SourceId  = transaction.SourceId;
            TargetId  = (transaction is Transfer transfer) ? transfer.TargetId : null;
            Amount    = transaction.Amount;
            Code      = result.Code;
        }

        public TransactionLogEntry(DateTime timeStamp, string type, string creatorId,
            string sourceId, string? targetId, decimal amount, bool success, TransactionErrorCode code)
            : base(timeStamp, success)
        {
            Type      = type; 
            CreatorId = creatorId; 
            SourceId  = sourceId;
            TargetId  = targetId;
            Amount    = amount;
            Code      = code;
        }
    }
}