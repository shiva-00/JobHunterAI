namespace JobHunter.API.DTOs;

public class JobDetailsDto
{
    public string Title { get; set; } = "";
    public string Url { get; set; } = "";
    public string PageTitle { get; set; } = "";
    public List<string> Skills { get; set; } = new();
}