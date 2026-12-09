using Bank_Management_System.Core.Enums;

namespace Bank_Management_System.Core.Models
{
    public class Employee : Person
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public EmployeePermission Permissions { get; set; }

        public Employee(string name, string id, string? phone, string? email,
                string userName, string password, EmployeePermission permissions) : base(name, id, phone, email)
        {
            UserName    = userName;
            Password    = password;
            Permissions = permissions;
        }

        public bool Has(EmployeePermission required)
        {
            return (Permissions & required) == required;
        }
    }
}
