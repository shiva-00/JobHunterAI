using JobHunter.API.Data;
using JobHunter.API.Models;
using JobHunter.API.Services;

namespace JobHunter.API.Services.V3;

public class ResumeProfileBuilderService
{
    private readonly ApplicationDbContext
        _context;

    private readonly ResumeSkillService
        _skillService;

    public ResumeProfileBuilderService(
        ApplicationDbContext context,
        ResumeSkillService skillService)
    {
        _context = context;
        _skillService = skillService;
    }

    public UserProfile BuildProfile()
    {
        var resume =
            _context.Resumes
                .OrderByDescending(
                    x => x.Id)
                .FirstOrDefault();

        if (resume == null)
        {
            return new UserProfile();
        }

        var skills =
            _skillService.ExtractSkills(
                resume.ResumeText);

        var profile =
            new UserProfile();

        profile.CurrentRole =
            DetectRole(
                resume.ResumeText);

        profile.ExperienceYears =
            2.1;

       profile.WorkSummary =
    BuildWorkSummary(
        resume.ResumeText);

        return profile;
    }

    private string DetectRole(
        string resumeText)
    {
        if (resumeText.Contains(
            "MIS",
            StringComparison.OrdinalIgnoreCase))
        {
            return "MIS Executive";
        }

        if (resumeText.Contains(
            "Data Analyst",
            StringComparison.OrdinalIgnoreCase))
        {
            return "Data Analyst";
        }

        return "Analyst";
    }

    private string BuildWorkSummary(
    string resumeText)
{
    var responsibilities =
        new List<string>();

    if (resumeText.Contains(
        "MIS Reporting",
        StringComparison.OrdinalIgnoreCase))
    {
        responsibilities.Add(
            "prepare MIS reports");
    }

    if (resumeText.Contains(
        "Operations Analytics",
        StringComparison.OrdinalIgnoreCase))
    {
        responsibilities.Add(
            "analyze operational data");
    }

    if (resumeText.Contains(
        "Data Modeling",
        StringComparison.OrdinalIgnoreCase))
    {
        responsibilities.Add(
            "perform data modeling");
    }

    return string.Join(
        ", ",
        responsibilities);
}
}