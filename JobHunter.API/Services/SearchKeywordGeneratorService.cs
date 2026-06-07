namespace JobHunter.API.Services;

public class SearchKeywordGeneratorService
{
    public List<string> GenerateKeywords(
        List<string> skills)
    {
        var keywords = new List<string>();

        // Designation-based searches
        keywords.AddRange(new List<string>
        {
            "MIS Executive",
            "MIS Analyst",
            "Data Analyst",
            "Business Analyst",
            "Reporting Analyst",
            "Power BI Developer",
            "BI Analyst",
            "SQL Developer",
            "SQL Analyst",
            "Management Information System"
        });

        // Skill combinations
        for (int i = 0; i < skills.Count; i++)
        {
            for (int j = i + 1; j < skills.Count; j++)
            {
                keywords.Add(
                    $"{skills[i]} {skills[j]}");
            }
        }

        return keywords
            .Distinct()
            .ToList();
    }
}