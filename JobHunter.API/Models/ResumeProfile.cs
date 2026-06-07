namespace JobHunter.API.Models;

public class ResumeProfile
{
    public string Role { get; set; }
        = string.Empty;

    public List<string> Skills { get; set; }
        = new();

    public double ExperienceYears { get; set; }
}