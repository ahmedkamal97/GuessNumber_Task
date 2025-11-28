namespace BFF.API
{
    public class AuthResponse
    {
        public bool IsSuccess { get; set; }
        public string Token { get; set; } = "";
        public int UserId { get; set; }
        public string Username { get; set; } = "";
    }
}
