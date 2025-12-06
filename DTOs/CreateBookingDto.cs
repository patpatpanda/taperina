namespace TaperiaBooking.DTOs
{
    // DTOs/CreateBookingDto.cs
    public class CreateBookingDto
    {
        public DateTime Date { get; set; }   // Endast datumdel
        public TimeSpan Time { get; set; }   // HH:mm, t.ex. 18:30
        public int Guests { get; set; }

        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
    }

}
