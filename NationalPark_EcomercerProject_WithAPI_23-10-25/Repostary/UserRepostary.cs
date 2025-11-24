using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Data_Access;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Model;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Repostary.IRepostary;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace NationalPark_EcomercerProject_WithAPI_23_10_25.Repostary
{
    public class UserRepostary : IUserRepostary
    {
        private readonly ApplicationDbContext _context;
        private readonly AppSettings _appSettings;
        public UserRepostary(ApplicationDbContext context ,IOptions<AppSettings> appSetting)
        {
            _context = context;
            _appSettings = appSetting.Value;
        }
        public User Authenticate(string username, string password)
        {
            var userInDb = _context.Users.FirstOrDefault(u => u.Username == username && u.Passward == password);
            if (userInDb == null) return null;
            //JWT Token
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_appSettings.Secret);
            var tokenDescriptor = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name,userInDb.Id.ToString()),
                    new Claim(ClaimTypes.Role,userInDb.Role)
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            userInDb.Token = tokenHandler.WriteToken(token);
            //****
            userInDb.Passward = "";
            return userInDb;
        }

        public bool IsUniqueUser(string username)
        {
            var userInDb = _context.Users.FirstOrDefault(u => u.Username == username);
            if (userInDb == null) return true; return false;
        }

        public User Register(string username, string password)
        {
            User user = new User()
            {
                Username = username,
                Passward = password,
                Role = "Admin"
            };
            _context.Users.Add(user);
            _context.SaveChanges();
            return user;
        }
    }
}
