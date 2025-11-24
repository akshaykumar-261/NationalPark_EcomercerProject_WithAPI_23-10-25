using NationalPark_EcomercerProject_WithAPI_23_10_25.Model;

namespace NationalPark_EcomercerProject_WithAPI_23_10_25.Repostary.IRepostary
{
    public interface IBookingRepostary
    {
        ICollection<Booking> GetBookings();
        Booking GetBooking(int bookingId);
        bool CreateBooking(Booking booking);
        bool UpdateBooking(Booking booking);
        bool DeleteBooking(Booking booking);
        bool Save();
    }
}
