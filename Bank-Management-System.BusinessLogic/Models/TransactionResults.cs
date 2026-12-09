using Bank_Management_System.Core.Enums;

namespace Bank_Management_System.Core.Models
{
    public abstract class TransactionResult
    {
        public abstract TransactionErrorCode Code { get; }

        public bool IsSuccessful
        {
            get
            {
                return Code == TransactionErrorCode.Success;
            }
        }
    }

    public class TransactionSuccess : TransactionResult
    {
        public decimal NewSourceBalance { get; }
        public decimal? NewTargetBalance { get; }

        public override TransactionErrorCode Code
        {
            get
            {
                return TransactionErrorCode.Success;
            }
        }

        public TransactionSuccess(decimal newSourceBalance, decimal? newTargetBalance = null)
        {
            NewSourceBalance = newSourceBalance;
            NewTargetBalance = newTargetBalance;
        }
    }

    public class InsufficientFunds : TransactionResult
    {
        public decimal RequestedFunds { get; }
        public decimal AvailableFunds { get; }

        public override TransactionErrorCode Code
        {
            get
            {
                return TransactionErrorCode.InsufficientFunds;
            }
        }

        public InsufficientFunds(decimal requestedFunds, decimal availableFunds)
        {
            RequestedFunds = requestedFunds;
            AvailableFunds = availableFunds;
        }
    }

    public class FrozenAccount : TransactionResult
    {
        public string AccountId { get; }
        public override TransactionErrorCode Code
        {
            get
            {
                return TransactionErrorCode.FrozenAccount;
            }
        }

        public FrozenAccount(string accountId)
        {
            AccountId = accountId;
        }
    }

    public class SameAccountTransfer : TransactionResult
    {
        public string AccountId { get; }
        public override TransactionErrorCode Code
        {
            get
            {
                return TransactionErrorCode.SameAccountTransfer;
            }
        }

        public SameAccountTransfer(string accountId)
        {
            AccountId = accountId;
        }
    }

    public class AccountNotFound : TransactionResult
    {
        public string AccountId { get; }
        public override TransactionErrorCode Code
        {
            get
            {
                return TransactionErrorCode.AccountNotFound;
            }
        }

        public AccountNotFound(string accountId)
        {
            AccountId = accountId;
        }
    }

    public class InvalidAmount : TransactionResult
    {
        public decimal Amount { get; }
        public override TransactionErrorCode Code
        {
            get
            {
                return TransactionErrorCode.InvalidAmount;
            }
        }
        public InvalidAmount(decimal amount) 
        {
            Amount = amount;
        }
    }

    public class PermissionDenied : TransactionResult
    {
        public EmployeePermission Required { get; }

        public override TransactionErrorCode Code
        {
            get
            {
                return TransactionErrorCode.PermissionDenied;
            }
        }

        public PermissionDenied(EmployeePermission required)
        {
            Required = required;
        }
    }
}
