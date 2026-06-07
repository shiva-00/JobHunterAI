using JobHunter.API.Data;
using JobHunter.API.Models;
using JobHunter.API.Services;

namespace JobHunter.API.Services.V3;

public class ResumeKnowledgeService
{
    private readonly ApplicationDbContext
        _context;

    private readonly ResumeSkillService
        _skillService;

    public ResumeKnowledgeService(
        ApplicationDbContext context,
        ResumeSkillService skillService)
    {
        _context = context;
        _skillService = skillService;
    }
    private List<string> ExtractProjects(
    string resumeText)
{
    var projects =
        new List<string>();

    if (resumeText.Contains(
        "Sales Performance Dashboard",
        StringComparison.OrdinalIgnoreCase))
    {
        projects.Add(
            "Sales Performance Dashboard");
    }

    if (resumeText.Contains(
        "Employee Attrition Analysis",
        StringComparison.OrdinalIgnoreCase))
    {
        projects.Add(
            "Employee Attrition Analysis");
    }

    if (resumeText.Contains(
        "E-Commerce Sales Analysis",
        StringComparison.OrdinalIgnoreCase))
    {
        projects.Add(
            "E-Commerce Sales Analysis");
    }

    return projects;
}

    public ResumeKnowledge BuildKnowledge()
    {
        var resume =
            _context.Resumes
                .OrderByDescending(x => x.Id)
                .FirstOrDefault();

        if (resume == null)
        {
            return new ResumeKnowledge();
        }

        var knowledge =
            new ResumeKnowledge();

        knowledge.OfficialRole =
    DetectOfficialRole(
        resume.ResumeText);

knowledge.FunctionalRole =
    DetectFunctionalRole(
        resume.ResumeText);

knowledge.TargetRole =
    DetectTargetRole(
        resume.ResumeText);

        knowledge.Skills =
            _skillService.ExtractSkills(
                resume.ResumeText);

        knowledge.Responsibilities =
    ExtractProfessionalResponsibilities(
        resume.ResumeText);
        knowledge.Projects =
    ExtractProjects(
        resume.ResumeText);

        knowledge.ExperienceYears =
    ExtractExperience(
        resume.ResumeText);

        return knowledge;
    }
    private double ExtractExperience(
    string resumeText)
{
    var match =
        System.Text.RegularExpressions.Regex
            .Match(
                resumeText,
                @"(\d+(\.\d+)?)\s+years of experience",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

    if (match.Success)
    {
        return double.Parse(
            match.Groups[1].Value);
    }

    return 0;
}
private string DetectOfficialRole(
    string resumeText)
{
    if (resumeText.Contains(
        "Representative, Operations",
        StringComparison.OrdinalIgnoreCase))
    {
        return "Representative, Operations";
    }

    return "Unknown";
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

        return "Analyst";
    }
    private string DetectFunctionalRole(
    string resumeText)
{
    if (resumeText.Contains(
        "Operations Analytics",
        StringComparison.OrdinalIgnoreCase)
        ||
        resumeText.Contains(
            "Data Reporting",
            StringComparison.OrdinalIgnoreCase))
    {
        return
            "Operations Analytics & Data Reporting";
    }

    return "General Operations";
}
private string DetectTargetRole(
    string resumeText)
{
    if (resumeText.Contains(
        "Data Analyst",
        StringComparison.OrdinalIgnoreCase))
    {
        return "Data Analyst";
    }

    if (resumeText.Contains(
        "Power BI",
        StringComparison.OrdinalIgnoreCase))
    {
        return "Power BI Analyst";
    }

    return "Analyst";
}

    private List<string>
    ExtractProfessionalResponsibilities(
        string resumeText)
{
    var responsibilities =
        new List<string>();

    if (resumeText.Contains(
        "Pulled and analyzed 300+ daily operational records",
        StringComparison.OrdinalIgnoreCase))
    {
        responsibilities.Add(
            "Analyzed 300+ daily operational records");
    }

    if (resumeText.Contains(
        "Created Excel dashboards",
        StringComparison.OrdinalIgnoreCase))
    {
        responsibilities.Add(
            "Created Excel dashboards");
    }

    if (resumeText.Contains(
        "Automated daily/ weekly/ monthly MIS reports",
        StringComparison.OrdinalIgnoreCase))
    {
        responsibilities.Add(
            "Automated MIS reports");
    }

    if (resumeText.Contains(
        "Conducted performance reviews",
        StringComparison.OrdinalIgnoreCase))
    {
        responsibilities.Add(
            "Conducted performance reviews");
    }

    if (resumeText.Contains(
        "Delivered actionable reports",
        StringComparison.OrdinalIgnoreCase))
    {
        responsibilities.Add(
            "Delivered actionable reports");
    }

    return responsibilities;
}
}