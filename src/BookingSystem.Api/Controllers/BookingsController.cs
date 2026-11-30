using BookingSystem.Api.Data;
using BookingSystem.Api.Dtos;
using BookingSystem.Api.Models;
using BookingSystem.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly BookingSystemDbContext _context;
        private readonly BookingService _bookingService;
        public BookingsController(BookingSystemDbContext context, BookingService bookingService)
        {
            _context = context;
            _bookingService = bookingService;
        }

        [HttpGet]
        public IActionResult GetAllBookings()
        {
            var result = _context.Bookings.ToList();
            return Ok(result);
        }

        [HttpPost]
        public IActionResult CreateBooking(CreateBookingRequest request)
        {
            var validName = !string.IsNullOrWhiteSpace(request.CustomerName);
            var validStartTime = DateTime.Now < request.StartTime;
            if (!validName)
            {
                return BadRequest("Du måste angiva ett namn.");
            }

            if (!validStartTime)
            {
                return BadRequest("Detta datumet är inte tillgängligt.");
            }

            var serviceType = _context.ServiceTypes.Find(request.ServiceTypeId);
            if (serviceType == null)
            {
                return BadRequest("Tjänsten du vill ha finns inte");
            }

            var endTime = request.StartTime + serviceType.Duration;

            if (!_bookingService.IsBookingAvailable(request.StartTime, endTime))
            {
                return Conflict("Du har valt en tid som krockar med en annan!");
            }

            var booking = new Booking
            {
                ServiceTypeId = request.ServiceTypeId,
                CustomerName = request.CustomerName,
                StartTime = request.StartTime,
                EndTime = endTime
            };

            _context.Bookings.Add(booking);
            _context.SaveChanges();

            return Ok(booking);
        }

        [HttpDelete("{id}")]
        public IActionResult CancelBooking(int id)
        {
            var booking = _context.Bookings.Find(id);

            if (booking == null)
            {
                return NotFound("The booking doesn't exist.");
            }

            _context.Bookings.Remove(booking);
            _context.SaveChanges();
            return NoContent();

        }
    }
}
