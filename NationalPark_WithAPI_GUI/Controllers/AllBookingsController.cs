//using Microsoft.AspNetCore.Mvc;
//using NationalPark_EcomercerProject_WithAPI_23_10_25.Model;
//using NationalPark_WithAPI_GUI.Repostary.IRepostary;
//using NationalPark_WithAPI_GUI.Utilitry;

//namespace NationalPark_WithAPI_GUI.Controllers
//{
//    public class AllBookingsController : Controller
//    {
//        private readonly IBookingRepository _bookingRepo;
//        private readonly INationalParkRepostary _nationalParkRepo;

//        public AllBookingsController(IBookingRepository bookingRepo, INationalParkRepostary nationalParkRepo)
//        {
//            _bookingRepo = bookingRepo;
//            _nationalParkRepo = nationalParkRepo;
//        }

//        // ✅ SHOW ALL BOOKINGS FOR SELECTED OR CURRENT MONTH
//        [HttpGet]
//        public async Task<IActionResult> AllBookings(int? month, int? year)
//        {
//            // 🔹 Get all bookings from API
//            var allBookings = await _bookingRepo.GetAllAsync(SD.BookingAPIPath);

//            // 🔹 Default to current month/year if not provided
//            int selectedMonth = month ?? DateTime.Now.Month;
//            int selectedYear = year ?? DateTime.Now.Year;

//            // 🔹 Filter bookings for selected month
//            var monthlyBookings = allBookings
//                .Where(b => b.VisitDate.Month == selectedMonth && b.VisitDate.Year == selectedYear)
//                .OrderBy(b => b.VisitDate)
//                .ToList();

//            // 🔹 Calculate summary info
//            ViewBag.SelectedMonth = selectedMonth;
//            ViewBag.SelectedYear = selectedYear;
//            ViewBag.TotalBookings = monthlyBookings.Count;
//            ViewBag.TotalRevenue = monthlyBookings
//                .Where(b => b.IsPaid)
//                .Sum(b => (b.Adults * 500) + (b.Children * 300));

//            // 🔹 Return view with bookings list
//            return View("AllBookings", monthlyBookings);
//        }


//    }
//}
using Microsoft.AspNetCore.Mvc;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Model;
using NationalPark_WithAPI_GUI.Repostary.IRepostary;
using NationalPark_WithAPI_GUI.Utilitry;

namespace NationalPark_WithAPI_GUI.Controllers
{
    public class AllBookingsController : Controller
    {
        private readonly IBookingRepository _bookingRepo;
        private readonly INationalParkRepostary _nationalParkRepo;

        public AllBookingsController(IBookingRepository bookingRepo, INationalParkRepostary nationalParkRepo)
        {
            _bookingRepo = bookingRepo;
            _nationalParkRepo = nationalParkRepo;
        }

        // ✅ SHOW ALL BOOKINGS FOR SELECTED OR CURRENT MONTH
        [HttpGet]
        public async Task<IActionResult> AllBookings(int? month, int? year)
        {
            // 🔹 Get all bookings from API
            var allBookings = await _bookingRepo.GetAllAsync(SD.BookingAPIPath);

            // 🔹 Default to current month/year if not provided
            int selectedMonth = month ?? DateTime.Now.Month;
            int selectedYear = year ?? DateTime.Now.Year;

            // 🔹 Filter bookings for selected month
            var monthlyBookings = allBookings
                .Where(b => b.VisitDate.Month == selectedMonth && b.VisitDate.Year == selectedYear)
                .OrderBy(b => b.VisitDate)
                .ToList();

            // 🔹 Calculate summary info
            ViewBag.SelectedMonth = selectedMonth;
            ViewBag.SelectedYear = selectedYear;
            ViewBag.TotalBookings = monthlyBookings.Count;
            ViewBag.TotalRevenue = monthlyBookings
                .Where(b => b.IsPaid)
                .Sum(b => (b.Adults * 500) + (b.Children * 300));

            // 🔹 Return view with bookings list
            return View("AllBookings", monthlyBookings);
        }

        // ✅ NEW FEATURE — SHOW SINGLE BOOKING DETAILS WITH PARK INFO
        [HttpGet]
        public async Task<IActionResult> BookingDetails(int id)
        {
            // 🔹 Get booking by ID from API
            var booking = await _bookingRepo.GetAsync(SD.BookingAPIPath, id);
            if (booking == null)
            {
                TempData["Error"] = "❌ Booking not found!";
                return RedirectToAction("AllBookings");
            }

            // 🔹 Fetch National Park details
            var park = await _nationalParkRepo.GetAsync(SD.NationalParkAPIPath, booking.NationalParkId);
            ViewBag.Park = park;

            // 🔹 Show BookingDetails.cshtml view
            return View("BookingDetails", booking);
        }
    }
}
