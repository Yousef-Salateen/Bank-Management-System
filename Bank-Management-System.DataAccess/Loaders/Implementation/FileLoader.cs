using Bank_Management_System.Core.Models;
using Bank_Management_System.DataAccess.Loaders.Interfaces;
using System.ComponentModel;

namespace Bank_Management_System.DataAccess.Loaders.Implementation
{
    public abstract class FileLoader<T, TReadOnly> : ILoader<T, TReadOnly>
    {
        protected const string Delimiter = "|";

        private readonly string _filePath;
        protected readonly List<T> Items;

        protected FileLoader(string filePath)
        {
            _filePath = filePath;
            EnsureFileExists();
            Items = LoadFromDisk();
        }

        protected abstract string GetId(T entity);
        protected abstract string Serialize(T entity);
        protected abstract T Deserialize(string line);
        public abstract IReadOnlyList<TReadOnly> GetAll();

        public T? GetById(string id)
        {
            return Items.FirstOrDefault(item => GetId(item) == id);
        }

        public void Add(T entity)
        {
            Items.Add(entity);
            SaveToDisk();
        }

        public bool Update(T entity)
        {
            string targetId = GetId(entity);
            int index = Items.FindIndex(item => GetId(item) == targetId);

            if (index == -1)
                return false;

            Items[index] = entity;
            SaveToDisk();
            return true;
        }

        public bool Delete(T entity)
        {
            string targetId = GetId(entity);
            int removed = Items.RemoveAll(item => GetId(item) == targetId);

            if (removed > 0)
                SaveToDisk();

            return removed > 0;
        }

        private void EnsureFileExists()
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrWhiteSpace(directory))
                Directory.CreateDirectory(directory);

            if (!File.Exists(_filePath))
                File.WriteAllText(_filePath, string.Empty);
        }

        private List<T> LoadFromDisk()
        {
            var result = new List<T>();

            foreach (string line in File.ReadAllLines(_filePath))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                result.Add(Deserialize(line));
            }

            return result;
        }

        private void SaveToDisk()
        {
            string tempPath = _filePath + ".tmp";
            var lines = Items.Select(Serialize);

            File.WriteAllLines(tempPath, lines);
            File.Move(tempPath, _filePath, true);
        }
    }
}
