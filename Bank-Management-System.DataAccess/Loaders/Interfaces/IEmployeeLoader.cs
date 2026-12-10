using Bank_Management_System.Core.Models;

namespace Bank_Management_System.DataAccess.Loaders.Interfaces
{
    public interface IEmployeeLoader : ILoader<Employee>
    {
        Employee? GetByUserName(string userName);
    }
}
