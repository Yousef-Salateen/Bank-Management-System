namespace Bank_Management_System.Core.Models
{
    public class LoginLogEntry : LogEntry
    {
        public string? Id { get; }
        public string? Permissions { get; }

        private LoginLogEntry(string? id, string? permissions, bool isSuccessful)
            : base(isSuccessful)
        {
            Id           = id;
            Permissions  = permissions;
        }
        public LoginLogEntry(DateTime timeStamp, string? id, string? permissions, bool isSuccessful)
            : base(timeStamp, isSuccessful)
        {
            Id = id;
            Permissions = permissions;
        }

        public LoginLogEntry(Person person, bool isSuccessful) :
            this(person.Id,
            person switch
            {
                Customer   => "Customer",
                Employee e => e.Permissions.ToString(),
                _          => throw new ArgumentException("Unsupported login entry")
            }, isSuccessful )
        {

        }
    }
}
