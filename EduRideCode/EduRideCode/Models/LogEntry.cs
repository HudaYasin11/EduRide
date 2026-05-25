using System;
using System.ComponentModel.DataAnnotations;

namespace EduRideCode.Models
{
    public class LogEntry
    {
        [Key]  // ← ADD THIS LINE
        public int LogId { get; set; }

        public DateTime Timestamp { get; set; }

        public string Level { get; set; }

        public string Service { get; set; }

        public string Message { get; set; }

        public string Exception { get; set; }

        public DateTime CreatedAt { get; set; }

        public LogEntry()
        {
            Timestamp = DateTime.Now;
            CreatedAt = DateTime.Now;
            Level = "";
            Service = "";
            Message = "";
            Exception = "";
        }
    }
}