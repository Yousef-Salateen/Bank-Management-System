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
    public class EmployeeManager : IEmployeeManager
    {
        private readonly IEmployeeLoader _employeeLoader;

        public EmployeeManager(IEmployeeLoader employeeLoader)
        {
            ArgumentNullException.ThrowIfNull(employeeLoader);
            _employeeLoader = employeeLoader;
        }

        public Employee? GetEmployee(string employeeId)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
                return null;

            return _employeeLoader.GetById(employeeId);
        }

        public Employee? GetByUserName(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
                return null;

            return _employeeLoader.GetByUserName(userName);
        }

        public IReadOnlyList<IReadOnlyEmployee> GetAllEmployees()
        {
            return _employeeLoader.GetAll();
        }

        public EmployeeResult CreateEmployee(
            Session session,
            string name,
            string? phone,
            string? email,
            string userName,
            string password,
            EmployeePermission permissions)
        {
            if (NotAuthorized(session, EmployeePermission.All))
                return EmployeeResult.Fail(EmployeeErrorCode.Unauthorized);

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(userName) ||
                string.IsNullOrWhiteSpace(password) ||
                ContainsDelimiter(name) ||
                ContainsDelimiter(phone) ||
                ContainsDelimiter(email) ||
                ContainsDelimiter(userName) ||
                ContainsDelimiter(password))
            {
                return EmployeeResult.Fail(EmployeeErrorCode.InvalidInput);
            }

            string trimmedUserName = userName.Trim();
            if (_employeeLoader.GetByUserName(trimmedUserName) is not null)
                return EmployeeResult.Fail(EmployeeErrorCode.UserNameTaken);

            string id = IdGenerator.NewEmployeeId();
            var employee = new Employee(
                name.Trim(),
                id,
                NormalizeOptional(phone),
                NormalizeOptional(email),
                trimmedUserName,
                password,
                permissions);

            _employeeLoader.Add(employee);
            return EmployeeResult.Ok(employee);
        }

        public EmployeeResult UpdateEmployee(
            Session session,
            string employeeId,
            string? phone,
            string? email,
            string userName,
            string? newPassword,
            EmployeePermission permissions)
        {
            if (NotAuthorized(session, EmployeePermission.All))
                return EmployeeResult.Fail(EmployeeErrorCode.Unauthorized);

            if (string.IsNullOrWhiteSpace(employeeId) ||
                string.IsNullOrWhiteSpace(userName) ||
                ContainsDelimiter(phone) ||
                ContainsDelimiter(email) ||
                ContainsDelimiter(userName) ||
                ContainsDelimiter(newPassword))
            {
                return EmployeeResult.Fail(EmployeeErrorCode.InvalidInput);
            }

            var employee = _employeeLoader.GetById(employeeId);
            if (employee is null)
                return EmployeeResult.Fail(EmployeeErrorCode.NotFound);

            string trimmedUserName = userName.Trim();
            var existingWithUserName = _employeeLoader.GetByUserName(trimmedUserName);
            if (existingWithUserName is not null && existingWithUserName.Id != employee.Id)
                return EmployeeResult.Fail(EmployeeErrorCode.UserNameTaken);

            employee.Phone = NormalizeOptional(phone);
            employee.Email = NormalizeOptional(email);
            employee.UpdateUserName(trimmedUserName);

            if (!string.IsNullOrWhiteSpace(newPassword))
                employee.UpdatePassword(newPassword);

            employee.UpdatePermissions(permissions);

            _employeeLoader.Update(employee);
            return EmployeeResult.Ok(employee);
        }

        public EmployeeResult DeleteEmployee(Session session, string employeeId)
        {
            if (NotAuthorized(session, EmployeePermission.All))
                return EmployeeResult.Fail(EmployeeErrorCode.Unauthorized);

            if (string.IsNullOrWhiteSpace(employeeId))
                return EmployeeResult.Fail(EmployeeErrorCode.InvalidInput);

            var employee = _employeeLoader.GetById(employeeId);
            if (employee is null)
                return EmployeeResult.Fail(EmployeeErrorCode.NotFound);

            if (employee.Id == session?.CurrentUser?.Id)
                return EmployeeResult.Fail(EmployeeErrorCode.InvalidInput);

            _employeeLoader.Delete(employee);
            return EmployeeResult.Ok();
        }

        private static bool NotAuthorized(Session? session, EmployeePermission permission)
        {
            return session is null || !session.IsActive || session?.CurrentUser is not Employee emp || !emp.Has(permission);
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