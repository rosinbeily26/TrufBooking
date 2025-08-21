using TrufBooking.DTO;
using TrufBooking.Models;
using TrufBooking.ServiceContract;

namespace TrufBooking.Services
{
    public class AuthService
    {
        private readonly IJwtService jwtService;
        public AuthService(IJwtService jwtService)
        {
            this.jwtService = jwtService;
        }
        public AuthenticationResponse isLogged(string userName, string pass)
        {
            
            AuthenticationResponse? authRes = null;
            if (userName == "Rosin" && pass == "Rosin")
            {
                AuthUser auth = new AuthUser()
                {
                    Id = 1,
                    Email = userName,
                    Person = userName
                };
                authRes = jwtService.CreateJwtToken(auth);
            }
            return authRes;
        }
    }
}
