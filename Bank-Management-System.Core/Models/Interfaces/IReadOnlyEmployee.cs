using Bank_Management_System.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bank_Management_System.Core.Models.Interfaces
{
    public interface IReadOnlyEmployee : IReadOnlyPerson
    {
        public string UserName { get; }
        public string Password { get; }
        public EmployeePermission Permissions { get; }
    }
}
