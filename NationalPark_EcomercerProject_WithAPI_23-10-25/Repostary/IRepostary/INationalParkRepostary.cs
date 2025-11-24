using NationalPark_EcomercerProject_WithAPI_23_10_25.Model;

namespace NationalPark_EcomercerProject_WithAPI_23_10_25.Repostary.IRepostary
{
    public interface INationalParkRepostary
    {
        ICollection<NationalPark> GetNationalParks();
        NationalPark GetNationalPark(int nationParkId);
        bool NationalParkExists(int nationalParkId);
        bool NationalParkExists(string nationalParkName);
        bool CreateNationalPark(NationalPark nationalPark);
        bool UpdateNationalPark(NationalPark nationalPark);
        bool DeleteNationalPark(NationalPark nationalPark);
            bool Save();
    }
}
