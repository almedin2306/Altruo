namespace RS1_2024_25.API.DTOs
{
    public class ChartDataDto
    {
        public List<string> Labels { get; set; } = new List<string>();
        public List<int> Data { get; set; } = new List<int>();
    }
}
