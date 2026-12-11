using Bank_Management_System.BusinessLogic.Enums;
using Bank_Management_System.BusinessLogic.Managers.Interfaces;
using Bank_Management_System.BusinessLogic.Models;
using Bank_Management_System.Core.Enums;
using Bank_Management_System.Core.Models;
using Bank_Management_System.Core.Models.Interfaces;
using Bank_Management_System.Core.Utilities;
using Bank_Management_System.DataAccess.Loaders.Interfaces;
using Bank_Management_System.Security;
using static System.Collections.Specialized.BitVector32;

namespace Bank_Management_System.BusinessLogic.Managers.Implementation
{
    public class CustomerManager : ICustomerManager
    {
        private readonly ILoader<Customer, IReadOnlyCustomer> _customerLoader;
        private readonly ILoader<Account, IReadOnlyAccount> _accountLoader;

        public CustomerManager(
            ILoader<Customer, IReadOnlyCustomer> customerLoader,
            ILoader<Account, IReadOnlyAccount> accountLoader)
        {
            ArgumentNullException.ThrowIfNull(customerLoader);
            ArgumentNullException.ThrowIfNull(accountLoader);

            _customerLoader = customerLoader;
            _accountLoader = accountLoader;
        }

        public Customer? GetCustomer(string customerId)
        {
            if (string.IsNullOrWhiteSpace(customerId))
                return null;

            return _customerLoader.GetById(customerId);
        }

        public IReadOnlyList<IReadOnlyCustomer> GetAllCustomers()
        {
            return _customerLoader.GetAll();
        }

        public CustomerResult CreateCustomer(Session session, string name, string? phone, string? email)
        {
            if (IsAuthorized(session, EmployeePermission.AddCustomer))
                return CustomerResult.Fail(CustomerErrorCode.Unauthorized);

            if (string.IsNullOrWhiteSpace(name) || ContainsDelimiter(name) ||
                ContainsDelimiter(phone) || ContainsDelimiter(email))
            {
                return CustomerResult.Fail(CustomerErrorCode.InvalidInput);
            }

            string id = IdGenerator.NewCustomerId();
            var customer = new Customer(
                name.Trim(),
                id,
                NormalizeOptional(phone),
                NormalizeOptional(email));

            _customerLoader.Add(customer);
            return CustomerResult.Ok(customer);
        }

        public CustomerResult UpdateCustomer(Session session, string customerId, string? phone, string? email)
        {
            if (IsAuthorized(session, EmployeePermission.EditCustomer))
                return CustomerResult.Fail(CustomerErrorCode.Unauthorized);

            if (string.IsNullOrWhiteSpace(customerId) ||
                ContainsDelimiter(phone) || ContainsDelimiter(email))
            {
                return CustomerResult.Fail(CustomerErrorCode.InvalidInput);
            }

            var customer = _customerLoader.GetById(customerId);
            if (customer is null)
                return CustomerResult.Fail(CustomerErrorCode.NotFound);

            customer.Phone = NormalizeOptional(phone);
            customer.Email = NormalizeOptional(email);

            _customerLoader.Update(customer);
            return CustomerResult.Ok(customer);
        }

        public CustomerResult DeleteCustomer(Session session, string customerId)
        {
            if (IsAuthorized(session, EmployeePermission.DeleteCustomer))
                return CustomerResult.Fail(CustomerErrorCode.Unauthorized);

            if (string.IsNullOrWhiteSpace(customerId))
                return CustomerResult.Fail(CustomerErrorCode.InvalidInput);

            var customer = _customerLoader.GetById(customerId);
            if (customer is null)
                return CustomerResult.Fail(CustomerErrorCode.NotFound);

            bool hasAccounts = _accountLoader.GetAll().Any(a => a.OwnerId == customerId);
            if (hasAccounts)
                return CustomerResult.Fail(CustomerErrorCode.CustomerHasAccounts);

            _customerLoader.Delete(customer);
            return CustomerResult.Ok();
        }

        private static bool IsAuthorized(Session? session, EmployeePermission permission)
        {
            return session?.CurrentUser is not Employee emp || !emp.Has(permission);
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static bool ContainsDelimiter(string? value)
        {
            return value is not null && value.Contains('|');
        }
    }
}