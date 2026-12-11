using Bank_Management_System.Security.Models;

namespace Bank_Management_System.Security.Managers.Interfaces
{
    public interface IAuthenticator
    {
        AuthResult LoginEmployee(string userName, string password);
        AuthResult LoginCustomer(string accountId, string pin);
        void Logout(Session session);
    }
}