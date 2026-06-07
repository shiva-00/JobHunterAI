using JobHunter.API.Models;

namespace JobHunter.API.Services.V2;

public class ResumeProfileService
{
    public ResumeProfile BuildProfile(
        string resumeText,
        List<string> skills)
    {
        var profile =
            new ResumeProfile();

        profile.Skills = skills
    .Distinct(StringComparer.OrdinalIgnoreCase)
    .ToList();

        if (resumeText.Contains(
            "MIS",
            StringComparison.OrdinalIgnoreCase))
        {
            profile.Role =
                "MIS Executive";
        }
        else if (resumeText.Contains(
            "Data Analyst",
            StringComparison.OrdinalIgnoreCase))
        {
            profile.Role =
                "Data Analyst";
        }
        else
        {
            profile.Role =
                "Analyst";
        }

        profile.ExperienceYears = 2.0;

        return profile;
    }
}