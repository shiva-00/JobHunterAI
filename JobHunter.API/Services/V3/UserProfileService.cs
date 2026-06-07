using JobHunter.API.Models;

namespace JobHunter.API.Services.V3;

public class UserProfileService
{
    public UserProfile GetProfile()
    {
        return new UserProfile
        {
            FullName = "Poojari Shiva Kumar",
            Email = "your-email@gmail.com",
            Phone = "9999999999",
            CurrentRole = "MIS Executive",
            ExperienceYears = 2.10,
            NoticePeriod = "Immediate",
            CurrentCTC = "",
            ExpectedCTC = "",
            LinkedInUrl = "",
            GitHubUrl = "",
            WorkSummary ="Prepare MIS reports, create dashboards, analyze business data, automate reporting processes, support stakeholders with reporting requirements, monitor KPIs, and provide data-driven insights using Excel, SQL, and Power BI.",
        };
        
    }
}