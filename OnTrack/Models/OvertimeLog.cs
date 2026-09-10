using System;
using System.Collections.Generic;

namespace OnTrack.Models
{
    public class OvertimeLog
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime WorkDate { get; set; }
        public DateTime CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; } // Henüz çıkış yapılmadıysa null
        public int TotalBreakMinutes { get; set; }
        public int NetWorkMinutes { get; set; }
        public string Status { get; set; } // "Pending", "Approved", "Rejected"
        public string Description { get; set; }

        // İlişkili mola kayıtlarını liste olarak tutmak için (Navigation Property)
        public List<BreakLog> BreakLogs { get; set; } = new List<BreakLog>();
    }
}