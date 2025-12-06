using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaperiaBooking.Data;
using TaperiaBooking.Models;

namespace TaperiaBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly AppDbContext _context;

        private const int MAX_TOTAL_GUESTS = 20;        // ← hemsidan
        private const int MAX_GUESTS_PER_BOOKING = 12;
        private static readonly TimeSpan SEATING_DURATION = TimeSpan.FromHours(2);

        public BookingsController(AppDbContext context)
        {
            _context = context;
        }

        // =====================================================
        // POST: api/bookings
        // =====================================================
        [HttpPost]
        public async Task<IActionResult> CreateBooking([FromBody] Booking booking)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (booking.Guests < 1 || booking.Guests > MAX_GUESTS_PER_BOOKING)
                return BadRequest($"Max {MAX_GUESTS_PER_BOOKING} gäster per bokning.");

            var bookingStart = booking.Date.Date + booking.Time;
            var bookingEnd = bookingStart.Add(SEATING_DURATION);

            // ✅ Hämta bokningar FÖRST (SQL-vänligt)
            var sameDayBookings = await _context.Bookings
                .Where(b => b.Date.Date == booking.Date.Date)
                .ToListAsync();

            // ✅ Tidslogik i C#
            var guestsInSlot = sameDayBookings
                .Where(b =>
                {
                    var start = b.Date.Date + b.Time;
                    var end = start.Add(SEATING_DURATION);
                    return start < bookingEnd && end > bookingStart;
                })
                .Sum(b => b.Guests);

            if (guestsInSlot + booking.Guests > MAX_TOTAL_GUESTS)
                return BadRequest("Den valda tiden är fullbokad.");

            booking.CreatedAt = DateTime.UtcNow;

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return Ok(booking);
        }

        // =====================================================
        // GET: api/bookings/availability
        // =====================================================
        [HttpGet("availability")]
        public async Task<IActionResult> GetAvailability([FromQuery] DateTime date)
        {
            var timeSlots = new[]
            {
                "12:00","12:30","13:00","13:30","14:00","14:30",
                "15:00","15:30","16:00","16:30",
                "17:00","17:30","18:00","18:30",
                "19:00","19:30","20:00","20:30",
                "21:00","21:30"
            };

            var bookings = await _context.Bookings
                .Where(b => b.Date.Date == date.Date)
                .ToListAsync();

            var result = timeSlots.Select(t =>
            {
                var slotStart = date.Date + TimeSpan.Parse(t);
                var slotEnd = slotStart.Add(SEATING_DURATION);

                var guestsInSlot = bookings
                    .Where(b =>
                    {
                        var start = b.Date.Date + b.Time;
                        var end = start.Add(SEATING_DURATION);
                        return start < slotEnd && end > slotStart;
                    })
                    .Sum(b => b.Guests);

                return new
                {
                    time = t,
                    available = guestsInSlot < MAX_TOTAL_GUESTS
                };
            });

            return Ok(result);
        }

        // =====================================================
        // GET: api/bookings (admin)
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> GetAllBookings()
        {
            var bookings = await _context.Bookings
                .OrderBy(b => b.Date)
                .ThenBy(b => b.Time)
                .ToListAsync();

            return Ok(bookings);
        }

        // =====================================================
        // DELETE: api/bookings/{id}
        // =====================================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
                return NotFound();

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
