using System;
using System.Collections.Generic;

namespace OnTrack.Models
{
    public class AppDbContext : IDisposable
    {
        // Model Tanımları (DbSet Yerine Proje İçi Veri Koleksiyonları)
        public List<Feedback> Feedbacks { get; set; } = new List<Feedback>();
        public List<Note> Notes { get; set; } = new List<Note>();
        public List<Reminder> Reminders { get; set; } = new List<Reminder>();
        public List<User> Users { get; set; } = new List<User>();

        public AppDbContext()
        {
            // Veritabanı bağlayana kadar test verisi doldurmak istersen burayı kullanabilirsin
        }

        public void Dispose()
        {
            // IDisposable hatasını engellemek için
        }
    }
}