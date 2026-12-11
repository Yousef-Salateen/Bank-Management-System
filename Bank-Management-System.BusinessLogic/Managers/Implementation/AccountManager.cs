using Bank_Management_System.BusinessLogic.Enums;
using Bank_Management_System.BusinessLogic.Managers.Interfaces;
using Bank_Management_System.BusinessLogic.Models;
using Bank_Management_System.Core.Enums;
using Bank_Management_System.Core.Models;
using Bank_Management_System.Core.Models.Interfaces;
using Bank_Management_System.Core.Utilities;
using Bank_Management_System.DataAccess.Loaders.Interfaces;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.BusinessLogic.Managers.Implementation
{
    public class AccountManager : IAccountManager
    {
        private readonly ILoader<Account, IReadOnlyAccount> _accountLoader;
        private readonly ILoader<Customer, IReadOnlyCustomer> _customerLoader;

        public AccountManager(
            ILoader<Account, IReadOnlyAccount> accountLoader,
            ILoader<Customer, IReadOnlyCustomer> customerLoader)
        {
            ArgumentNullException.ThrowIfNull(accountLoader);
            ArgumentNullException.ThrowIfNull(customerLoader);

            _accountLoader = accountLoader;
            _customerLoader = customerLoader;
        }

        public Account? GetAccount(string accountId)
        {
            if (string.IsNullOrWhiteSpace(accountId))
                return null;

            return _accountLoader.GetById(accountId);
        }

        public IReadOnlyList<IReadOnlyAccount> GetAccountsOf(string customerId)
        {
            if (string.IsNullOrWhiteSpace(customerId))
                return Array.Empty<IReadOnlyAccount>();

            return _accountLoader.GetAll()
                .Where(a => a.OwnerId == customerId)
                .ToList()
                .AsReadOnly();
        }

        public AccountResult OpenAccount(Session session, string customerId, string pin)
        {
            if (NotAuthorized(session, EmployeePermission.OpenAccount))
                return AccountResult.Fail(AccountErrorCode.Unauthorized);

            if (string.IsNullOrWhiteSpace(customerId) ||
                string.IsNullOrWhiteSpace(pin) ||
                pin.Contains('|'))
            {
                return AccountResult.Fail(AccountErrorCode.InvalidInput);
            }

            var customer = _customerLoader.GetById(customerId);
            if (customer is null)
                return AccountResult.Fail(AccountErrorCode.NotFound);

            int existingCount = _accountLoader.GetAll().Count(a => a.OwnerId == customerId);
            if (existingCount >= Customer.maxAccounts)
                return AccountResult.Fail(AccountErrorCode.AccountLimitReached);

            string id = IdGenerator.NewAccountId();
            var account = new Account(id, pin.Trim(), customerId);

            _accountLoader.Add(account);
            return AccountResult.Ok(account);
        }

        public AccountResult Freeze(Session session, string accountId)
        {
            if (NotAuthorized(session, EmployeePermission.FreezeAccount))
                return AccountResult.Fail(AccountErrorCode.Unauthorized);

            if (string.IsNullOrWhiteSpace(accountId))
                return AccountResult.Fail(AccountErrorCode.InvalidInput);

            var account = _accountLoader.GetById(accountId);
            if (account is null)
                return AccountResult.Fail(AccountErrorCode.NotFound);

            if (!account.Freeze())
                return AccountResult.Fail(AccountErrorCode.AlreadyFrozen);

            _accountLoader.Update(account);
            return AccountResult.Ok(account);
        }

        public AccountResult Unfreeze(Session session, string accountId)
        {
            if (NotAuthorized(session, EmployeePermission.FreezeAccount))
                return AccountResult.Fail(AccountErrorCode.Unauthorized);

            if (string.IsNullOrWhiteSpace(accountId))
                return AccountResult.Fail(AccountErrorCode.InvalidInput);

            var account = _accountLoader.GetById(accountId);
            if (account is null)
                return AccountResult.Fail(AccountErrorCode.NotFound);

            if (!account.Unfreeze())
                return AccountResult.Fail(AccountErrorCode.NotFrozen);

            _accountLoader.Update(account);
            return AccountResult.Ok(account);
        }

        public AccountResult DeleteAccount(Session session, string accountId)
        {
            if (NotAuthorized(session, EmployeePermission.DeleteAccount))
                return AccountResult.Fail(AccountErrorCode.Unauthorized);

            if (string.IsNullOrWhiteSpace(accountId))
                return AccountResult.Fail(AccountErrorCode.InvalidInput);

            var account = _accountLoader.GetById(accountId);
            if (account is null)
                return AccountResult.Fail(AccountErrorCode.NotFound);

            if (account.Balance > 0)
                return AccountResult.Fail(AccountErrorCode.AccountHasBalance);

            _accountLoader.Delete(account);
            return AccountResult.Ok();
        }

        private static bool NotAuthorized(Session? session, EmployeePermission permission)
        {
            return session is null || !session.IsActive || session?.CurrentUser is not Employee emp || !emp.Has(permission);
        }
    }
}