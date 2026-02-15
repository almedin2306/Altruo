namespace RS1_2024_25.API.DTOs
{
    public class LoginResponseDto
    {
        public required int Id { get; set; }
        public required string Email { get; set; }
        public required string Token { get; set; }

        public required string Role { get; set; }
    }
}
