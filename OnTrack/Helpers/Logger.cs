using System;
using System.Data.SqlClient;

namespace OnTrack.Helpers
{
    public static class Logger
    {
        
        // Veritabanına yeni bir hareket kaydı ekler.
        // UserId 'null' gönderilirse veritabanına NULL olarak kaydedilir.
        
        public static void WriteLog(int? userId, string actionType, string description)
        {
            try
            {
                string query = @"INSERT INTO ActivityLogs (UserId, ActionType, Description, CreatedDate) 
                                VALUES (@UserId, @ActionType, @Description, GETDATE())";

                SqlParameter[] parameters = {
                    new SqlParameter("@UserId", (object)userId ?? DBNull.Value),
                    new SqlParameter("@ActionType", actionType ?? ""),
                    new SqlParameter("@Description", description ?? "")
                };

                DbHelper.ExecuteNonQuery(query, parameters);
            }
            catch (Exception ex)
            {
                // Loglama hatası uygulamanın çökmesine sebep olmasın
                System.Diagnostics.Debug.WriteLine("Log yazma hatası: " + ex.Message);
            }
        }
    }
}