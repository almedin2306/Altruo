namespace RS1_2024_25.API.DTOs
{
    public class OrganizerPagedResultDto
    {

        public List<OrganizerListDto> Data { get; set; } = new List<OrganizerListDto>();
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
    }
}
