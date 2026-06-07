namespace JobHunter.API.Services;

public class ResumeSkillService
{
    public List<string> ExtractSkills(string resumeText)
    {
        var knownSkills = new List<string>
        {
            "SQL",
            "Power BI",
            "Excel",
            "Python",
            "Pandas",
            "NumPy",
            "DAX",
            "Power Query",
            "Git",
            "Data Modeling",
            "Power BI",
            "PostgreSQL",
            "MySQL",
            "Oracle"
        };

        var foundSkills = new List<string>();

        foreach (var skill in knownSkills)
        {
            if (resumeText.Contains(skill,
                StringComparison.OrdinalIgnoreCase))
            {
                foundSkills.Add(skill);
            }
        }

        return foundSkills;
    }
}
