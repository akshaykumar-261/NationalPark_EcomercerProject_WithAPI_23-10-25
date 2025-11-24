namespace NationalPark_WithAPI_GUI.Utilitry
{
    public static class SD
    {
        // ✅ Base URL for your API project
        public static string APIBaseUrl = "https://localhost:7059/";

        // ✅ National Park API endpoint
        public static string NationalParkAPIPath = APIBaseUrl + "api/NationalPark";

        // ✅ Trail API endpoint
        public static string TrailAPIPath = APIBaseUrl + "api/trail";

        // ✅ Booking API endpoint
        public static string BookingAPIPath = APIBaseUrl + "api/booking";
    }
}
