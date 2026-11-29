
namespace Blaze.Logging
{
    /// <summary>
    /// Writes timestamped diagnostic messages to a log file.
    /// </summary>
    public class LogWriter : IDisposable
    {
        private readonly StreamWriter? writer;
        private readonly object lockObject = new();

        /// <summary>
        /// Gets whether file logging is enabled.
        /// </summary>
        public bool Enabled => writer != null;

        public LogWriter(bool enabled = false, string filePath = "logs/blaze.log")
        {
            if (!enabled)
                return;

            string? directory = Path.GetDirectoryName(filePath);

            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            writer = new StreamWriter(filePath, append: true)
            {
                AutoFlush = true
            };
        }

        /// <summary>
        /// Writes a timestamped message to the log file.
        /// </summary>
        public void Log(string message)
        {
            if (writer == null)
                return;

            lock (lockObject)
            {
                writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}");
            }
        }

        public void Dispose()
        {
            lock (lockObject)
            {
                writer?.Dispose();
            }
        }
    }
}
