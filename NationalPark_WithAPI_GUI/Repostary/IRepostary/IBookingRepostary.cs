using NationalPark_EcomercerProject_WithAPI_23_10_25.Model;
using NationalPark_WithAPI_GUI.Models;
using System.Threading.Tasks;

namespace NationalPark_WithAPI_GUI.Repostary.IRepostary
{
    public interface IBookingRepository : IRepostary<Booking>
    {
        Task<bool> CreateAsync(string url, Booking booking);
    }
}
