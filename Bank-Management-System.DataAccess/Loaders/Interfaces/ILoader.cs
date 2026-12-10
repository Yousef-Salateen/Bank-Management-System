namespace Bank_Management_System.DataAccess.Loaders.Interfaces
{
    public interface ILoader<T>
    {
        const string delimiter = "|";
        T? GetById(string id);
        IReadOnlyList<T> GetAll();
        void Add(T entity);
        bool Update(T entity);
        bool Delete(T entity);
    }
}
