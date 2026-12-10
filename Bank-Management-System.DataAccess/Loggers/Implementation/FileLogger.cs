using Bank_Management_System.Core.Models;
using Bank_Management_System.DataAccess.Loggers.Interfaces;

namespace Bank_Management_System.DataAccess.Loggers
{
    public abstract class FileLogger<T> : ILogger<T> where T : LogEntry
    {
        protected const string Delimiter = "|";

        private readonly string _filePath;
        protected readonly List<T> Entries;

        protected FileLogger(string filePath)
        {
            _filePath = filePath;
            EnsureFileExists();
            Entries = LoadFromDisk();
        }

        protected abstract string Serialize(T entry);
        protected abstract T Deserialize(string line);
        protected abstract bool MatchesId(T entry, string id);

        public void Log(T entry)
        {
            ArgumentNullException.ThrowIfNull(entry);

            Entries.Add(entry);
            File.AppendAllText(_filePath, Serialize(entry) + Environment.NewLine);
        }

        public IReadOnlyList<T> ReadHistoryOf(string id)
        {
            return Entries.Where(entry => MatchesId(entry, id)).ToList().AsReadOnly();
        }

        public IReadOnlyList<T> ReadAll()
        {
            return Entries.AsReadOnly();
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
    }
}