namespace RS1_2024_25.API.DTOs
{
    public class UserMeResponseDto
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string? ProfilePicture { get; set; }
    }
}
