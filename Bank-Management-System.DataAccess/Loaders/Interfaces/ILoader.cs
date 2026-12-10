namespace Bank_Management_System.DataAccess.Loaders.Interfaces
{
    public interface ILoader<T, TReadOnly>
    {
        T? GetById(string id);
        IReadOnlyList<TReadOnly> GetAll();
        void Add(T entity);
        bool Update(T entity);
        bool Delete(T entity);
    }
}
