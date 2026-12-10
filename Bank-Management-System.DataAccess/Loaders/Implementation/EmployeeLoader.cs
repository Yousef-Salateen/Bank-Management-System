using Bank_Management_System.Core.Enums;
using Bank_Management_System.Core.Models;
using Bank_Management_System.Core.Models.Interfaces;
namespace Bank_Management_System.DataAccess.Loaders.Implementation
{
    public class EmployeeLoader : FileLoader<Employee, IReadOnlyEmployee>
    {
        public EmployeeLoader(string filePath) : base(filePath)
        {
        }
        protected override string GetId(Employee entity)
        {
            return entity.Id;
        }
        protected override string Serialize(Employee entity)
        {
            return $"{entity.Id}|{entity.Name}|{entity.UserName}|{entity.Password}|{entity.Email}|{entity.Phone}|{entity.Permissions}";
        }

        enum EmployeeFields
        {
            Id,
            Name,
            UserName,
            Password,
            Email,
            Phone,
            Permissions,
            Count // This will always be the last element to represent the number of fields
        }

        protected override Employee Deserialize(string line)
        {
            var parts = line.Split(Delimiter);
            if (parts.Length != (int)EmployeeFields.Count)
                throw new FormatException($"Invalid data format: {line}");
            return new Employee(parts[(int)EmployeeFields.Id], parts[(int)EmployeeFields.Name], parts[(int)EmployeeFields.UserName], 
                parts[(int)EmployeeFields.Password], parts[(int)EmployeeFields.Email], parts[(int)EmployeeFields.Phone], 
                (EmployeePermission)(int.Parse(parts[(int)EmployeeFields.Permissions])));
        }
        public override IReadOnlyList<IReadOnlyEmployee> GetAll()
        {
            return Items.AsReadOnly();
        }
    }
}
