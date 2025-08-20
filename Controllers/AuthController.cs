using Microsoft.AspNetCore.Mvc;
using TrufBooking.Models;


namespace TrufBooking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        // GET: api/<AuthController>
        [HttpGet]
        public ActionResult<User> isLogged(User user)
        {
            var isUserValid = false;
            if(user.UserName=="Rosin" && user.Password == "Rosin")
            {
                isUserValid = true;
            }
            return Ok(isUserValid);
        }

        
    }
}
