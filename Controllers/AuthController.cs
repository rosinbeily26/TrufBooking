using Microsoft.AspNetCore.Mvc;
using TrufBooking.DTO;
using TrufBooking.Models;
using TrufBooking.Services;


namespace TrufBooking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        // GET: api/<AuthController>
        readonly public AuthService authService;
        public AuthController(AuthService authService)
        {
            this.authService = authService;
        }
        [HttpGet("isLogged")]
        public AuthenticationResponse isLogged(string userName, string  pass)
        {
            AuthenticationResponse authRes = authService.isLogged(userName, pass);

            return authRes;
        }

        
    }
}
