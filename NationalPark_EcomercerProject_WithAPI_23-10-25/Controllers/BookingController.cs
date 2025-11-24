using Microsoft.AspNetCore.Mvc;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Model;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Repostary.IRepostary;

namespace NationalPark_EcomercerProject_WithAPI_23_10_25.Controllers
{
    [Route("api/booking")]
    [ApiController]
    public class BookingController : Controller
    {
        private readonly IBookingRepostary _bookingRepo;
        private readonly INationalParkRepostary _parkRepo;

        public BookingController(IBookingRepostary bookingRepo, INationalParkRepostary parkRepo)
        {
            _bookingRepo = bookingRepo;
            _parkRepo = parkRepo;
        }

        // ✅ GET: All Bookings
        [HttpGet]
        public IActionResult GetBookings()
        {
            var bookings = _bookingRepo.GetBookings();
            return Ok(bookings);
        }

        // ✅ GET: Booking by ID
        [HttpGet("{id:int}")]
        public IActionResult GetBooking(int id)
        {
            var booking = _bookingRepo.GetBooking(id);
            if (booking == null)
                return NotFound(new { message = "Booking not found." });

            return Ok(booking);
        }

        // ✅ POST: Create New Booking
        [HttpPost]
        public IActionResult CreateBooking([FromBody] Booking booking)
        {
            if (booking == null)
                return BadRequest(new { message = "Invalid booking data." });

            // 🚫 Prevent booking for past or same-day visit
            if (booking.VisitDate.Date <= DateTime.UtcNow.Date)
                return BadRequest(new { message = "Please choose a future visit date." });

            // 🚫 Check if park exists
            if (!_parkRepo.NationalParkExists(booking.NationalParkId))
                return BadRequest(new { message = "Selected National Park does not exist." });

            // ✅ Save booking
            var result = _bookingRepo.CreateBooking(booking);
            if (!result)
                return StatusCode(500, new { message = "Something went wrong while saving the booking." });

            // ✅ Return 201 Created
            return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, booking);
        }

        // ✅ PUT: Update Payment Status (Called After Stripe Payment Success)
        [HttpPut("UpdatePaymentStatus/{email}")]
        public IActionResult UpdatePaymentStatus(string email)
        {
            if (string.IsNullOrEmpty(email))
                return BadRequest(new { message = "Email cannot be empty." });

            // ✅ Get the latest unpaid booking for this email
            var booking = _bookingRepo.GetBookings()
                                      .Where(b => b.Email.ToLower() == email.ToLower())
                                      .OrderByDescending(b => b.Id)
                                      .FirstOrDefault();

            if (booking == null)
                return NotFound(new { message = "Booking not found for the given email." });

            // ✅ Update payment flag
            booking.IsPaid = true;

            bool updated = _bookingRepo.UpdateBooking(booking);
            if (!updated)
                return StatusCode(500, new { message = "Error updating payment status." });

            return Ok(new
            {
                message = "✅ Payment status updated successfully.",
                bookingId = booking.Id,
                booking.Email,
                booking.IsPaid
            });
        }
    }
}

