using Bank_Management_System.Core.Models.Interfaces;

namespace Bank_Management_System.Core.Models
{
    public class Account : IReadOnlyAccount
    {
        public string Id { get; }
        public string Pin { get; private set; }
        public string OwnerId { get; }
        public decimal Balance { get; private set; }
        public bool IsFrozen { get; private set; }

        public Account(string id, string pin, string ownerId, decimal balance, bool isFrozen)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);
            ArgumentException.ThrowIfNullOrWhiteSpace(ownerId);
            ArgumentOutOfRangeException.ThrowIfNegative(balance, nameof(balance));
            Id = id;
            Pin = pin;
            OwnerId = ownerId;
            Balance = balance;
            IsFrozen = isFrozen;
        }

        public Account(string id, string pin, string ownerId) : this(id, pin, ownerId, 0, false)
        {

        }
        public void UpdatePin(string newPin)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(newPin);
            Pin = newPin;
        }

        public TransactionResult Withdraw(decimal amount)
        {
            if (amount <= 0) return new InvalidAmount(amount);
            if (IsFrozen) return new FrozenAccount(Id);
            if (Balance < amount) return new InsufficientFunds(amount, Balance);
            Balance -= amount;
            return new TransactionSuccess(Balance);
        }

        public TransactionResult Deposit(decimal amount)
        {
            if (amount <= 0) return new InvalidAmount(amount);
            if (IsFrozen) return new FrozenAccount(Id);
            Balance += amount;
            return new TransactionSuccess(Balance);
        }

        public bool Freeze()
        {
            if (IsFrozen) return false;
            IsFrozen = true;
            return true;
        }

        public bool Unfreeze()
        {
            if (!IsFrozen) return false;
            IsFrozen = false;
            return true;
        }
    }
}
