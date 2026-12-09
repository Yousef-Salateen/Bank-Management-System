namespace Bank_Management_System.Core.Models
{
    public class Customer : Person
    {
        public const int maxAccounts = 2;
        private readonly List<string> _accountIds = new();
        public IReadOnlyList<string> AccountIds
        { 
            get 
            { 
                return _accountIds;
            }
        }

        public bool TryAddAccount(string accountId)
        {
            if (accountId is null) return false;
            if (_accountIds.Count >= maxAccounts) return false;
            if (_accountIds.Contains(accountId)) return false;
            _accountIds.Add(accountId);
            return true;
        }

        public Customer(string name, string id, string? phone, string? email,
                string? firstAcc, string? secondAcc) : base(name, id, phone, email)
        {
            if (firstAcc is not null) TryAddAccount(firstAcc);
            if (secondAcc is not null) TryAddAccount(secondAcc);
        }

        public Customer(string name, string id, string? phone, string? email,
                string? firstAcc) : this(name, id, phone, email, firstAcc, null)
        {

        }

        public Customer(string name, string id, string? phone, string? email) :
                this(name, id, phone, email, null, null)
        {

        }
    }
}
