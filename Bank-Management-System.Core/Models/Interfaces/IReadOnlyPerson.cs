namespace Bank_Management_System.Core.Models.Interfaces
{
    public interface IReadOnlyPerson
    {
        public string Name { get; }
        public string Id { get; }
        public string? Phone { get; }
        public string? Email { get; }
    }
}
