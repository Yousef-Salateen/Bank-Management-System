using Bank_Management_System.Core.Enums;

namespace Bank_Management_System.Core.Models.Interfaces
{
    public interface IReadOnlyEmployee : IReadOnlyPerson
    {
        public string UserName { get; }
        public string Password { get; }
        public EmployeePermission Permissions { get; }
    }
}
