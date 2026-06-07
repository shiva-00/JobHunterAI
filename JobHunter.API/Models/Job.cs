namespace JobHunter.API.Models;

public class Job
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Company { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string JobUrl { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Source { get; set; } = string.Empty;

    public DateTime PostedDate { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}