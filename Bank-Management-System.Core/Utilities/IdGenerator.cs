namespace Bank_Management_System.Core.Utilities
{
    public static class IdGenerator
    {
        public static string NewCustomerId()
        {
            return "C" + Guid.NewGuid().ToString("N");
        }
        public static string NewAccountId()
        {
            return "A" + Guid.NewGuid().ToString("N");
        }
        public static string NewEmployeeId()
        {
            return "E" + Guid.NewGuid().ToString("N");
        }
    }
}
