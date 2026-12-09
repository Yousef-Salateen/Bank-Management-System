using Bank_Management_System.Core.Models;

namespace Bank_Management_System.Security
{
    public class Session
    {
        public Person CurrentUser { get; }
        public Account? ActiveAccount { get; }
        public DateTime LoginTimestamp { get; } = DateTime.UtcNow;

        public Employee? CurrentEmployee
        {
            get
            {
                return CurrentUser is Employee e ? e : null;
            }
        }
        public Customer? CurrentCustomer
        {
            get
            {
                return CurrentUser is Customer c ? c : null;
            }
        }

        public Session(Person currentUser, Account? activeAccount)
        {
            CurrentUser   = currentUser;
            ActiveAccount = activeAccount;
        }
    }
}
