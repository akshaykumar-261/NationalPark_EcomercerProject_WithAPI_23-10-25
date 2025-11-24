using System.ComponentModel.DataAnnotations.Schema;

namespace NationalPark_EcomercerProject_WithAPI_23_10_25.Model
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Passward { get; set; }
        public string Role { get; set; }
        [NotMapped]
        public string Token { get; set; }
    }
}
