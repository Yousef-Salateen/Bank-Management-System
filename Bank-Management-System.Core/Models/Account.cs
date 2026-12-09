namespace Bank_Management_System.Core.Models
{
    public class Account
    {
        public string Id { get; }
        public string Pin { get; internal set; }
        public string OwnerId { get; }
        public decimal Balance { get; internal set; }
        public bool IsFrozen { get; internal set; }

        public Account(string id, string pin, string ownerId, decimal balance, bool isFrozen)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);
            ArgumentException.ThrowIfNullOrWhiteSpace(ownerId);
            if (balance < 0) throw new ArgumentOutOfRangeException(nameof(balance));
            Id       = id;
            Pin      = pin;
            OwnerId  = ownerId;
            Balance  = balance;
            IsFrozen = isFrozen;
        }

        public Account(string id, string pin, string ownerId) : this(id, pin, ownerId, 0, false)
        {

        }
    }
}
