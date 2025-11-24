using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Model;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Repostary.IRepostary;

namespace NationalPark_EcomercerProject_WithAPI_23_10_25.Controllers
{
    [Route("api/user")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepostary _userRepostray;
        public UserController(IUserRepostary userRepostary)
        {
            _userRepostray = userRepostary;
        }
        [HttpPost("register")]
        public IActionResult Register([FromBody] User user)
        {
            if(ModelState.IsValid)
            {
                var isUniqueUser = _userRepostray.IsUniqueUser(user.Username);
                if (!isUniqueUser) return BadRequest("User in use!!");
                var userInfo = _userRepostray.Register(user.Username, user.Passward);
                if (userInfo == null) return NotFound();
                user = userInfo;
            }
            return Ok(user);
        }
        [HttpPost("login")]
        public IActionResult Login([FromBody] User user)
        {
            var userInDb = _userRepostray.Authenticate(user.Username, user.Passward);
            if (userInDb == null) return BadRequest("Wrong user/pwd");
            return Ok(userInDb);
        }
    }
}
