using System;

namespace OnTrack.Models
{
    public class LogEntry
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string LogLevel { get; set; } // Info, Warning, Error
        public string User { get; set; }
        public string Module { get; set; }
        public string Message { get; set; }

        public LogEntry()
        {
            Timestamp = DateTime.Now;
        }

        public LogEntry(int id, string logLevel, string user, string module, string message)
        {
            Id = id;
            Timestamp = DateTime.Now;
            LogLevel = logLevel;
            User = user;
            Module = module;
            Message = message;
        }
    }
}   