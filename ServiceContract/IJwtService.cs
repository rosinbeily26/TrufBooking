using TrufBooking.DTO;
using TrufBooking.Models;



namespace TrufBooking.ServiceContract
{
    public interface IJwtService
    { 
        AuthenticationResponse CreateJwtToken(AuthUser authUser);
    }
}
