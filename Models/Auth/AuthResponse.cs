namespace Novitsky.Models.Auth
{
    public class AuthResponse
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
        public long Expiration { get; set; }
    }
}