using Bank_Management_System.DataAccess.Loaders.Interfaces;
using Bank_Management_System.Core.Models;

namespace Bank_Management_System.DataAccess.Loaders.Implementation
{
    internal class AccountLoader : ILoader<Account>
    {
        private readonly List<Account> _accounts = new();

        public Account? GetById(string id)
        {
            return _accounts.FirstOrDefault(account => account.Id == id);
        }
        public IReadOnlyList<Account> GetAll()
        {
            return _accounts.ToList();
        }
        public void Add(Account entity)
        {
            if(_accounts.Any(account => account.Id == entity.Id))
            {
                throw new InvalidOperationException($"Account with ID {entity.Id} already exists.");
            }
            _accounts.Add(entity);
        }
        public void Update(Account entity)
        {
            var index = _accounts.FindIndex(account => account.Id == entity.Id);
            if (index != -1)
            {
                _accounts[index] = entity;
            }
        }
        public void Delete(Account entity)
        {
            _accounts.Remove(entity);
        }
    }
}
