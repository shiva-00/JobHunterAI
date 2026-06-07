namespace JobHunter.API.Models;

public class ResumeKnowledge
{
    public string Role { get; set; }
        = string.Empty;

    public List<string> Skills { get; set; }
        = new();

    public List<string> Responsibilities { get; set; }
        = new();

    public List<string> Projects { get; set; }
        = new();

    public double ExperienceYears { get; set; }
    public string OfficialRole { get; set; }
    = string.Empty;

    public string FunctionalRole { get; set; }
        = string.Empty;

    public string TargetRole { get; set; }
        = string.Empty;
}