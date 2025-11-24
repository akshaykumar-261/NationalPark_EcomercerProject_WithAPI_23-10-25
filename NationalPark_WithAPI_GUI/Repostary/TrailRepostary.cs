using NationalPark_WithAPI_GUI.Models;
using NationalPark_WithAPI_GUI.Repostary.IRepostary;

namespace NationalPark_WithAPI_GUI.Repostary
{
    public class TrailRepostary : Repostary<Trail>,ITrailRepostary
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public TrailRepostary(IHttpClientFactory httpClientFactory):base(httpClientFactory) 
        {
            _httpClientFactory = httpClientFactory;
        }
    }
}
