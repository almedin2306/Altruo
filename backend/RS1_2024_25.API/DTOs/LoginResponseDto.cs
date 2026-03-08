namespace RS1_2024_25.API.DTOs
{
    public class LoginResponseDto
    {
        public required int Id { get; set; }
        public required string Email { get; set; }
        public required string Token { get; set; }  // Access token (15 min)
        public required string Role { get; set; }
        public required string RefreshToken { get; set; }  // Refresh token (7 days)
        public required DateTime AccessTokenExpiry { get; set; }
    }

    public class RefreshRequestDto
    {
        public required string RefreshToken { get; set; }
    }
}