using System;

namespace OnTrack.Models
{
    public class BreakLog
    {
        public int Id { get; set; }
        public int OvertimeLogId { get; set; }
        public string BreakType { get; set; } // "Yemek Molası", "Çay Molası" vb.
        public int PlannedDuration { get; set; } // Dakika cinsinden
        public DateTime BreakStartTime { get; set; }
        public DateTime? BreakEndTime { get; set; } // Mola devam ediyorsa null
        public int ActualDuration { get; set; }
        public bool IsOverdue { get; set; } // Mola aşımı var mı?
    }
}