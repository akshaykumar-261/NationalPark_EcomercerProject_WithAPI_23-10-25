using NationalPark_EcomercerProject_WithAPI_23_10_25.Data_Access;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Model;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Repostary.IRepostary;

namespace NationalPark_EcomercerProject_WithAPI_23_10_25.Repostary
{
    public class BookingRepostary : IBookingRepostary
    {
        private readonly ApplicationDbContext _context;
        public BookingRepostary(ApplicationDbContext context)
        {
            _context = context;
        }

        public bool CreateBooking(Booking booking)
        {
            _context.Bookings.Add(booking);
            return Save();
        }


        public bool DeleteBooking(Booking booking)
        {
            _context.Bookings.Remove(booking);
            return Save();
        }

        public Booking GetBooking(int bookingId)
        {
            return _context.Bookings.FirstOrDefault(b => b.Id == bookingId);
        }

        public ICollection<Booking> GetBookings()
        {
            return _context.Bookings.ToList();
        }

        public bool Save()
        {
            return _context.SaveChanges() > 0;
        }

        public bool UpdateBooking(Booking booking)
        {
            _context.Bookings.Update(booking);
            return Save();
        }
    }
}
