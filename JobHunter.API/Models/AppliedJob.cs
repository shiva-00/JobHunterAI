namespace JobHunter.API.Models;

public class AppliedJob
{
    public int Id { get; set; }

    public string JobTitle { get; set; } = string.Empty;

    public string Company { get; set; } = string.Empty;

    public string ApplyUrl { get; set; } = string.Empty;

    public DateTime AppliedDate { get; set; }
}