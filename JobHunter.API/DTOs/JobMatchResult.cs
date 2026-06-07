namespace JobHunter.API.DTOs;

public class JobMatchResult
{
    public string JobTitle { get; set; }

    public string Company { get; set; }

    public int MatchPercentage { get; set; }

    public List<string> MissingSkills { get; set; }
    public bool IsApplied { get; set; }

    public string ApplyUrl { get; set; }
    public string MatchLevel { get; set; } = string.Empty;
}