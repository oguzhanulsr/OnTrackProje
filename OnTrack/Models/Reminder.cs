using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OnTrack.Models
{
    public class Reminder
    {
        public int ReminderId { get; set; }
        public string Title { get; set; }
        public string Note { get; set; }
        public DateTime ReminderDate { get; set; }
        public int UserId { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
    