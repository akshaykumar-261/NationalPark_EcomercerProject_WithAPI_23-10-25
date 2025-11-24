using NationalPark_WithAPI_GUI.Models;
using NationalPark_WithAPI_GUI.Repostary.IRepostary;

namespace NationalPark_WithAPI_GUI.Repostary
{
    public class NationalParkRepostary : Repostary<NationalPark>,INationalParkRepostary

    {
        private readonly IHttpClientFactory _httpClientFactory;
        public NationalParkRepostary(IHttpClientFactory httpClientFactory):base(httpClientFactory) 
        {
            _httpClientFactory = httpClientFactory;
        }
    }
}
