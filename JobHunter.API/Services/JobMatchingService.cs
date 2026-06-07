namespace JobHunter.API.Services;

public class JobMatchingService
{
    public int CalculateMatchPercentage(
        List<string> resumeSkills,
        List<string> jobSkills)
    {
        if (jobSkills.Count == 0)
            return 0;

        int matchedSkills =
            jobSkills.Count(js =>
                resumeSkills.Any(rs =>
                    rs.Equals(
                        js,
                        StringComparison.OrdinalIgnoreCase)));

        return (matchedSkills * 100)
            / jobSkills.Count;
    }

    public List<string> GetMissingSkills(
        List<string> resumeSkills,
        List<string> jobSkills)
    {
        return jobSkills
            .Where(js =>
                !resumeSkills.Any(rs =>
                    rs.Equals(
                        js,
                        StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }
}