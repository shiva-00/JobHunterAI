namespace JobHunter.API.Services;

public class JobSearchService
{
    public List<string> GenerateKeywords(
        List<string> skills)
    {
        var keywords = new List<string>();

        var targetRoles = new List<string>
        {
            "MIS Analyst",
            "MIS Executive",
            "Data Analyst",
            "Reporting Analyst",
            "Operations Analyst",
            "Power BI Analyst"
        };

        foreach (var role in targetRoles)
        {
            foreach (var skill in skills.Take(3))
            {
                keywords.Add($"{role} {skill}");
            }
        }

        return keywords.Distinct().ToList();
    }
}