using Bank_Management_System.BusinessLogic.Managers.Implementation;
using Bank_Management_System.BusinessLogic.Managers.Interfaces;
using Bank_Management_System.DataAccess.Loaders.Implementation;
using Bank_Management_System.DataAccess.Loggers.Implementation;
using Bank_Management_System.Security.Managers.Implementation;
using Bank_Management_System.Security.Managers.Interfaces;

string Dir = "Data";
Directory.CreateDirectory(Dir);

var employeeLoader = new EmployeeLoader(Path.Combine(Dir, "Employees.txt"));
var customerLoader = new CustomerLoader(Path.Combine(Dir, "Customers.txt"));
var accountLoader = new AccountLoader(Path.Combine(Dir, "Accounts.txt"));
var transactionLogger = new TransactionLogger(Path.Combine(Dir, "Transactions.txt"));
var loginLogger = new LoginLogger(Path.Combine(Dir, "LoginLogs.txt"));

IAuthenticator authenticator = new Authenticator(employeeLoader, accountLoader, customerLoader, loginLogger);
IEmployeeManager employeeManager = new EmployeeManager(employeeLoader);
ICustomerManager customerManager = new CustomerManager(customerLoader, accountLoader);
IAccountManager accountManager = new AccountManager(accountLoader, customerLoader);
ITransactionManager transactionManager = new TransactionManager(accountLoader, transactionLogger);