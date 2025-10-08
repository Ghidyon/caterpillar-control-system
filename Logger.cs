using System.Globalization;

namespace CaterpillarControlSystem
{
    internal sealed class Logger : IDisposable
    {
        private StreamWriter _logWriter;

        public Logger(string path)
        {
            _logWriter = new StreamWriter(path, append: true) { AutoFlush = true };
            LogEvent("Logger Initialized");
        }

        public void LogEvent(string msg)
            => _logWriter.WriteLine($"[{DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture)}] {msg}");

        public void Dispose() => _logWriter.Close();
    }
}