namespace JobHunter.API.Services;

public class JobMatchService
{
    public double CalculateMatch(
        List<string> resumeSkills,
        List<string> jobSkills)
    {
        if (!jobSkills.Any())
            return 0;

        var matchedSkills = resumeSkills
            .Intersect(jobSkills,
                StringComparer.OrdinalIgnoreCase)
            .Count();

        return Math.Round(
            (double)matchedSkills / jobSkills.Count * 100,
            2);
    }
}