using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Desktop.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string TimeText => $"{StartTime:HH:mm} - {EndTime:HH:mm}";
    }
}
