using Bank_Management_System.Core.Models;
using Bank_Management_System.DataAccess.Loaders.Interfaces;
using System.ComponentModel;

namespace Bank_Management_System.DataAccess.Loaders.Implementation
{
    public abstract class FileLoader<T> : ILoader<T>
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

        public T? GetById(string id)
        {
            return Items.FirstOrDefault(item => GetId(item) == id);
        }

        public IReadOnlyList<T> GetAll()
        {
            return Items.AsReadOnly();
        }

        public void Add(T entity)
        {
            Items.Add(entity);
            SaveToDisk();
        }

        public void Update(T entity)
        {
            string targetId = GetId(entity);
            int index = Items.FindIndex(item => GetId(item) == targetId);

            if (index == -1)
                throw new KeyNotFoundException($"Entity with ID '{targetId}' was not found.");

            Items[index] = entity;
            SaveToDisk();
        }

        public void Delete(T entity)
        {
            string targetId = GetId(entity);
            int removed = Items.RemoveAll(item => GetId(item) == targetId);

            if (removed > 0)
                SaveToDisk();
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
