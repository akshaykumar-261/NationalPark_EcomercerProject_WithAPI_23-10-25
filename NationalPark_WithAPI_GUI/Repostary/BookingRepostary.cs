using NationalPark_EcomercerProject_WithAPI_23_10_25.Model;
using NationalPark_WithAPI_GUI.Models;
using NationalPark_WithAPI_GUI.Repostary.IRepostary;
using NationalPark_WithAPI_GUI.Utilitry;

namespace NationalPark_WithAPI_GUI.Repostary
{
    public class BookingRepository : Repostary<Booking>, IBookingRepository
    {
        private readonly IHttpClientFactory _clientFactory;

        public BookingRepository(IHttpClientFactory clientFactory) : base(clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task<bool> CreateAsync(string url, Booking booking)
        {
            return await base.CreateAsync(url, booking);
        }
    }
}
