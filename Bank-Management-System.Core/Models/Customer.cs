using Bank_Management_System.Core.Models.Interfaces;

namespace Bank_Management_System.Core.Models
{
    public class Customer : Person, IReadOnlyCustomer
    {
        public const int maxAccounts = 2;

        public Customer(string name, string id, string? phone, string? email) :
                base(name, id, phone, email)
        {

        }
    }
}
