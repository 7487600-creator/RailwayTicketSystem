using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public enum BookingStatus { Pending, Confirmed, Cancelled }

    public class Booking
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int RouteId { get; set; }
        public string Class { get; set; } = "Плацкарт";
        public string Seat { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public BookingStatus Status { get; set; }
        public decimal Price { get; set; }
    }
}
