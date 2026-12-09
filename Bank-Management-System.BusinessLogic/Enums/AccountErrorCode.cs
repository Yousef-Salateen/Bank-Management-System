namespace Bank_Management_System.BusinessLogic.Enums
{
    public enum AccountErrorCode
    {
        Success = 0,
        Unauthorized,
        NotFound,
        InvalidInput,
        AccountLimitReached,
        AccountHasBalance,
        AlreadyFrozen,
        NotFrozen
    }
}