namespace RS1_2024_25.API.DTOs
{
    public class RegisterResponseDto
    {
        public required int Id { get; set; }
        public required string Email { get; set; }
        public required string Token { get; set; }
    }
}
