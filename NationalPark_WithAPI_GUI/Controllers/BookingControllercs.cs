using Microsoft.AspNetCore.Mvc;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Model;
using NationalPark_WithAPI_GUI.Models.ViewModel;
using NationalPark_WithAPI_GUI.Repostary.IRepostary;
using NationalPark_WithAPI_GUI.Utilitry;
using NationalPark_WithAPI_GUI.Services;
using Stripe.Checkout;
using System.Net.Http;

namespace NationalPark_WithAPI_GUI.Controllers
{
    public class BookingController : Controller
    {
        private readonly IBookingRepository _bookingRepo;
        private readonly INationalParkRepostary _nationalParkRepo;
        private readonly ITrailRepostary _trailRepo;
        private readonly IConfiguration _configuration;
        private readonly EmailService _emailService;

        public BookingController(
            IBookingRepository bookingRepo,
            INationalParkRepostary nationalParkRepo,
            ITrailRepostary trailRepo,
            IConfiguration configuration,
            EmailService emailService)
        {
            _bookingRepo = bookingRepo;
            _nationalParkRepo = nationalParkRepo;
            _trailRepo = trailRepo;
            _configuration = configuration;
            _emailService = emailService;
        }

        // ✅ GET: Create Booking Page (with date availability check)
        [HttpGet]
        public async Task<IActionResult> Create(DateTime? selectedDate = null)
        {
            var parks = await _nationalParkRepo.GetAllAsync(SD.NationalParkAPIPath);

            BookingVM vm = new BookingVM
            {
                Booking = new Booking(),
                NationalParkList = parks
            };

            // ✅ If a date is selected, check availability for that date
            if (selectedDate.HasValue)
            {
                var allBookings = await _bookingRepo.GetAllAsync(SD.BookingAPIPath);
                int bookingCount = allBookings.Count(b => b.VisitDate.Date == selectedDate.Value.Date);

                if (bookingCount >= 2)
                {
                    TempData["BookingFull"] = $"❌ All bookings are full for {selectedDate.Value:dd MMM yyyy}";
                }
                else
                {
                    TempData["AvailableSlots"] = $"✅ {5 - bookingCount} slots left for {selectedDate.Value:dd MMM yyyy}";
                }
            }

            return View(vm);
        }

        // ✅ POST: Save Booking with seat & daily booking limit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingVM bookingVM)
        {
            if (ModelState.IsValid)
            {
                int totalPersons = bookingVM.Booking.Adults + bookingVM.Booking.Children;

                // ✅ Per booking limit: max 5 persons
                if (totalPersons > 5)
                {
                    TempData["Error"] = "❌ Only 5 persons can be booked at one time!";
                    bookingVM.NationalParkList = await _nationalParkRepo.GetAllAsync(SD.NationalParkAPIPath);
                    return View(bookingVM);
                }

                // ✅ Check daily booking limit (max 5 bookings per date)
                var allBookings = await _bookingRepo.GetAllAsync(SD.BookingAPIPath);
                int bookingCount = allBookings.Count(b => b.VisitDate.Date == bookingVM.Booking.VisitDate.Date);
                if (bookingCount >= 5)
                {
                    TempData["BookingFull"] = $"❌ All bookings are full for {bookingVM.Booking.VisitDate:dd MMM yyyy}";
                    bookingVM.NationalParkList = await _nationalParkRepo.GetAllAsync(SD.NationalParkAPIPath);
                    return View(bookingVM);
                }

                // ✅ Future date validation
                if (bookingVM.Booking.VisitDate <= DateTime.Now)
                {
                    ModelState.AddModelError("", "Visit date must be a future date!");
                    return View(bookingVM);
                }

                // ✅ Save booking
                bool result = await _bookingRepo.CreateAsync(SD.BookingAPIPath, bookingVM.Booking);
                if (result)
                {
                    // ✅ Store temporary data for Summary Page
                    TempData["BookingName"] = bookingVM.Booking.Name;
                    TempData["Phone"] = bookingVM.Booking.Phone;
                    TempData["Email"] = bookingVM.Booking.Email;
                    TempData["Adults"] = bookingVM.Booking.Adults;
                    TempData["Children"] = bookingVM.Booking.Children;
                    TempData["NationalParkId"] = bookingVM.Booking.NationalParkId;
                    TempData["VisitDate"] = bookingVM.Booking.VisitDate.ToString();

                    return RedirectToAction("Summary");
                }
            }

            bookingVM.NationalParkList = await _nationalParkRepo.GetAllAsync(SD.NationalParkAPIPath);
            return View(bookingVM);
        }

        // ✅ SUMMARY PAGE (After Booking)
        [HttpGet]
        public async Task<IActionResult> Summary()
        {
            string name = TempData["BookingName"]?.ToString();
            string phone = TempData["Phone"]?.ToString();
            string email = TempData["Email"]?.ToString();
            int adults = Convert.ToInt32(TempData["Adults"] ?? 0);
            int children = Convert.ToInt32(TempData["Children"] ?? 0);
            int parkId = Convert.ToInt32(TempData["NationalParkId"] ?? 0);
            DateTime visitDate = DateTime.Parse(TempData["VisitDate"]?.ToString() ?? DateTime.Now.ToString());

            var park = await _nationalParkRepo.GetAsync(SD.NationalParkAPIPath, parkId);

            int adultRate = 500;
            int childRate = 300;
            int totalAmount = (adults * adultRate) + (children * childRate);

            ViewBag.Name = name;
            ViewBag.Email = email;
            ViewBag.Phone = phone;
            ViewBag.Adults = adults;
            ViewBag.Children = children;
            ViewBag.TotalPersons = adults + children;
            ViewBag.TotalAmount = totalAmount;
            ViewBag.Park = park;
            ViewBag.VisitDate = visitDate;
            return View();
        }

        // ✅ STRIPE PAYMENT — Proceed to Payment
        [HttpPost]
        public IActionResult ProceedToPayment(string name, string email, string phone, int adults, int children, int totalAmount)
        {
            var domain = "https://localhost:7006/"; 

            var options = new SessionCreateOptions
            {
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            UnitAmount = totalAmount * 100, // Stripe uses paisa
                            Currency = "inr",
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = "National Park Booking"
                            },
                        },
                        Quantity = 1,
                    },
                },
                Mode = "payment",
                SuccessUrl = domain + "Booking/PaymentSuccess?email=" + email + "&name=" + name,
                CancelUrl = domain + "Booking/Summary"
            };

            var service = new SessionService();
            Session session = service.Create(options);

            Response.Headers.Add("Location", session.Url);
            return new StatusCodeResult(303);
        }

        // ✅ PAYMENT SUCCESS — Email + Update Status + Log
        [HttpGet]
        public async Task<IActionResult> PaymentSuccess(string email, string name)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var apiUrl = $"{SD.BookingAPIPath}/UpdatePaymentStatus/{email}";
                    var response = await client.PutAsync(apiUrl, null);

                    if (response.IsSuccessStatusCode)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"✅ Payment status updated successfully for {email}");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"❌ Failed to update payment status for {email}. API Response: {response.StatusCode}");
                        Console.ResetColor();
                    }
                }
                // ✅ Send confirmation email
                _emailService.SendBookingConfirmation(email, name, "National Park Visit", DateTime.Now.AddDays(1));
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"⚠️ Error in PaymentSuccess: {ex.Message}");
                Console.ResetColor();
            }
            return View();
        }
    }
}
