namespace JobHunter.API.DTOs;

public class ResumeAnalysisResult
{
    public int ResumeScore { get; set; }

    public List<string> SkillsFound { get; set; } = [];

    public List<string> MissingSkills { get; set; } = [];

    public string SuggestedRole { get; set; } = "";
}