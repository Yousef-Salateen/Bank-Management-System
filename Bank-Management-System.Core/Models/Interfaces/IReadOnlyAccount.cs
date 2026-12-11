namespace Bank_Management_System.Core.Models.Interfaces
{
    public interface IReadOnlyAccount
    {
        public string Id { get; }
        public string Pin { get; }
        public string OwnerId { get; }
        public decimal Balance { get; }
        public bool IsFrozen { get; }
    }
}
