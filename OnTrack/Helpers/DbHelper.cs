using System;
using System.Data;
using System.Data.SqlClient;

namespace OnTrack
{
    public static class DbHelper
    {
        // Bağlantı adresi .env dosyasından çekiliyor
        private static string connectionString => Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");

        // Bağlantı nesnesini döndüren metod
        public static SqlConnection GetConnection()
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new Exception("Veritabanı bağlantı cümlesi .env dosyasında bulunamadı! Lütfen .env dosyanızı kontrol edin.");
            }

            return new SqlConnection(connectionString);
        }

        // SELECT sorguları için DataTable döndüren metod
        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // INSERT, UPDATE, DELETE işlemleri için etkilenen satır sayısını döndüren metod
        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // 1. MESAİ BAŞLATMA
        public static int StartOvertime(int userId, string description)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO OvertimeLogs (UserId, WorkDate, CheckInTime, Status, Description) 
                                VALUES (@UserId, GETDATE(), GETDATE(), 'Pending', @Description);
                                SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Description", (object)description ?? DBNull.Value);

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        // 2. MOLA BAŞLATMA
        public static int StartBreak(int overtimeLogId, string breakType, int plannedDuration)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO BreakLogs (OvertimeLogId, BreakType, PlannedDuration, BreakStartTime) 
                                VALUES (@OvertimeLogId, @BreakType, @PlannedDuration, GETDATE());
                                SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@OvertimeLogId", overtimeLogId);
                    cmd.Parameters.AddWithValue("@BreakType", breakType);
                    cmd.Parameters.AddWithValue("@PlannedDuration", plannedDuration);

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        // 3. MOLA BİTİRME
        public static void EndBreak(int breakLogId, int overtimeLogId)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string query = @"
            DECLARE @StartTime DATETIME, @EndTime DATETIME, @Planned INT, @Actual INT, @IsOverdue BIT;
            SET @EndTime = GETDATE();
            
            SELECT @StartTime = BreakStartTime, @Planned = PlannedDuration 
            FROM BreakLogs WHERE Id = @BreakLogId;

            SET @Actual = DATEDIFF(MINUTE, @StartTime, @EndTime);
            SET @IsOverdue = CASE WHEN @Actual > @Planned THEN 1 ELSE 0 END;

            UPDATE BreakLogs 
            SET BreakEndTime = @EndTime, ActualDuration = @Actual, IsOverdue = @IsOverdue 
            WHERE Id = @BreakLogId;

            UPDATE OvertimeLogs 
            SET TotalBreakMinutes = ISNULL(TotalBreakMinutes, 0) + @Actual 
            WHERE Id = @OvertimeLogId;";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BreakLogId", breakLogId);
                    cmd.Parameters.AddWithValue("@OvertimeLogId", overtimeLogId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // 4. MESAİ BİTİRME
        public static void EndOvertime(int overtimeLogId)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string query = @"
            DECLARE @CheckIn DATETIME, @CheckOut DATETIME, @TotalBreak INT, @GrossMinutes INT, @NetMinutes INT;
            SET @CheckOut = GETDATE();

            SELECT @CheckIn = CheckInTime, @TotalBreak = ISNULL(TotalBreakMinutes, 0) 
            FROM OvertimeLogs WHERE Id = @OvertimeLogId;

            SET @GrossMinutes = DATEDIFF(MINUTE, @CheckIn, @CheckOut);
            SET @NetMinutes = @GrossMinutes - @TotalBreak;

            UPDATE OvertimeLogs 
            SET CheckOutTime = @CheckOut, NetWorkMinutes = @NetMinutes 
            WHERE Id = @OvertimeLogId;";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@OvertimeLogId", overtimeLogId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}