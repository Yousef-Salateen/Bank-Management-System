using Bank_Management_System.Core.Models.Interfaces;

namespace Bank_Management_System.Core.Models
{
    public abstract class Person : IReadOnlyPerson
    {
        public string Name { get; }
        public string Id { get; }
        public string? Phone { get; set; } = null;
        public string? Email { get; set; } = null;

        public Person(string name, string id, string? phone, string? email)
        {
            Name = name;
            Id = id;
            Phone = phone;
            Email = email;
        }
    }
}
