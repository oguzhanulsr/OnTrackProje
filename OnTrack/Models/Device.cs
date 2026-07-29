using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnTrack.Models
{
    public class Device
    {
        public int DeviceID { get; set; }
        public string DeviceName { get; set; }
        public string BrandModel { get; set; }
        public string SerialNumber { get; set; }
        public int AssignedUserID { get; set; }
        public DateTime WarrantyEndDate { get; set; }
        public string Status { get; set; }
    }
}