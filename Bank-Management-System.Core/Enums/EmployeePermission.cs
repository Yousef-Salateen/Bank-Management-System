namespace Bank_Management_System.Core.Enums;

[Flags]
public enum EmployeePermission
{
    None           = 0,
    AddCustomer    = 1 << 0,
    EditCustomer   = 1 << 1,
    DeleteCustomer = 1 << 2,
    OpenAccount    = 1 << 3,
    DeleteAccount  = 1 << 4,
    Deposit        = 1 << 5,
    Withdraw       = 1 << 6,
    Transfer       = 1 << 7,
    FreezeAccount  = 1 << 8,
    ViewLogs       = 1 << 9,
    All          = -1,
}