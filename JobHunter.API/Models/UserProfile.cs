namespace JobHunter.API.Models;

public class UserProfile
{
    public string FullName { get; set; }
        = string.Empty;

    public string Email { get; set; }
        = string.Empty;

    public string Phone { get; set; }
        = string.Empty;

    public string CurrentRole { get; set; }
        = string.Empty;

    public double ExperienceYears { get; set; }

    public string NoticePeriod { get; set; }
        = string.Empty;

    public string CurrentCTC { get; set; }
        = string.Empty;

    public string ExpectedCTC { get; set; }
        = string.Empty;

    public string LinkedInUrl { get; set; }
        = string.Empty;

    public string GitHubUrl { get; set; }
        = string.Empty;
    public string WorkSummary { get; set; }
        = string.Empty;
}