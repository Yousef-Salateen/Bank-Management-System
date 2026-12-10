using Bank_Management_System.Core.Models;
using Bank_Management_System.Core.Models.Interfaces;

namespace Bank_Management_System.DataAccess.Loaders.Interfaces
{
    public interface IEmployeeLoader : ILoader<Employee, IReadOnlyEmployee>
    {
        Employee? GetByUserName(string userName);
    }
}
