using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnTrack
{
    public static class UserSession
    {
        public static int CurrentUserID { get; set; }
        public static string CurrentUsername { get; set; }

        //  Yeni Eklenen Rol Bilgileri
        public static int CurrentRoleID { get; set; }
        public static string CurrentRoleName { get; set; }
    }
}