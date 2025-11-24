using NationalPark_EcomercerProject_WithAPI_23_10_25.Model;

namespace NationalPark_EcomercerProject_WithAPI_23_10_25.Repostary.IRepostary
{
    public interface IUserRepostary
    {
        bool IsUniqueUser(string username);
        User Authenticate(string username, string password);
        User Register(string username, string password);
    }
}
