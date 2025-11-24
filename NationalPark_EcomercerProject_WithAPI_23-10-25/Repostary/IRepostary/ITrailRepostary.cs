using NationalPark_EcomercerProject_WithAPI_23_10_25.Model;

namespace NationalPark_EcomercerProject_WithAPI_23_10_25.Repostary.IRepostary
{
    public interface ITrailRepostary
    {
        ICollection<Trail> GetTrails();
        Trail GetTrail(int trailId);
        bool TrailExists(int trailId);
        bool TrailExists(string trailName);
        bool CreateTrail(Trail trail);
        bool UpdateTrail(Trail trail);
        bool DeleteTrail(Trail trail);
        bool Save();
        ICollection<Trail> GetTrailsInNationalPark(int nationalParkId);
    }
}
