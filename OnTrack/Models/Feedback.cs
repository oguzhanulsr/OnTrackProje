using System;

namespace OnTrack.Models
{
    public class Feedback
    {
        public int FeedbackID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }

        public string CreatedBy { get; set; }
        public string AssignedTo { get; set; }
        public string ImagePath { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}