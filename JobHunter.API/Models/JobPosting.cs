namespace JobHunter.API.Models;

public class JobPosting
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Company { get; set; } = string.Empty;

    public string Skills { get; set; } = string.Empty;

    public string ApplyUrl { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }
        = DateTime.UtcNow;
    public string PostedDateText { get; set; } = string.Empty;
}