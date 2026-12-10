using Bank_Management_System.Security;

namespace Bank_Management_System.BusinessLogic.Managers.Interfaces
{
    public interface IAuthenticator
    {
        Session? LoginEmployee(string userName, string password);
        Session? LoginCustomer(string accountId, string pin);
        void Logout(Session session);
    }
}
