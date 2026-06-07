using JobHunter.API.Models;

namespace JobHunter.API.Services.V2;

public class DynamicKeywordService
{
    public List<string> GenerateKeywords(
        ResumeProfile profile)
    {
        var keywords =
            new List<string>();

        if (profile.Role.Contains(
            "MIS",
            StringComparison.OrdinalIgnoreCase))
        {
            keywords.Add(
                "MIS Executive");

            keywords.Add(
                "MIS Analyst");

            keywords.Add(
                "Reporting Analyst");

            keywords.Add(
                "Data Analyst");
        }

        if (profile.Skills.Any(
            x => x.Equals(
                "Power BI",
                StringComparison.OrdinalIgnoreCase)))
        {
            keywords.Add(
                "Power BI Analyst");

            keywords.Add(
                "BI Analyst");
        }

        return keywords
            .Distinct()
            .ToList();
    }
}