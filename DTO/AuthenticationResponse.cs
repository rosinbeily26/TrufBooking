namespace TrufBooking.DTO
{
    public class AuthenticationResponse
    {
        public string Person { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string Tokken { get; set; } = string.Empty;
        public DateTime Expiration { get; set; } 

    }
}
