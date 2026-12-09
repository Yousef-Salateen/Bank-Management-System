namespace Bank_Management_System.Core.Enums;

public enum TransactionErrorCode
{
    Success              = 0,
    InsufficientFunds   = 101,
    FrozenAccount        = 102,
    SameAccountTransfer  = 103,
    AccountNotFound      = 104,
    InvalidAmount        = 105,
    PermissionDenied = 106
}