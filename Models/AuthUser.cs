namespace TrufBooking.Models
{
    public class AuthUser
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;

        public string Person { get; set; } = string.Empty;
    }
}
