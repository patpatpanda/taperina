using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaperiaBooking.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";

        public DateTime Date { get; set; }

        [Column("TimeSlot")]
        public TimeSpan Time { get; set; }

        public int Guests { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
