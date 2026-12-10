using Bank_Management_System.Core.Enums;
using Bank_Management_System.Core.Models.Interfaces;
using System.Net.NetworkInformation;

namespace Bank_Management_System.Core.Models
{
    public class Employee : Person, IReadOnlyEmployee
    {
        public string UserName { get; private set; }
        public string Password { get; private set; }
        public EmployeePermission Permissions { get; private set; }

        public Employee(string name, string id, string? phone, string? email,
                string userName, string password, EmployeePermission permissions) : base(name, id, phone, email)
        {
            UserName = userName;
            Password = password;
            Permissions = permissions;
        }

        public bool Has(EmployeePermission required)
        {
            return (Permissions & required) == required;
        }

        public void UpdatePassword(string newPassword)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(newPassword);
            Password = newPassword;
        }

        public void UpdatePermissions(EmployeePermission newPermissions)
        {
            Permissions = newPermissions;
        }

        public void UpdateUserName(string newUserName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(newUserName);
            UserName = newUserName;
        }
    }
}
