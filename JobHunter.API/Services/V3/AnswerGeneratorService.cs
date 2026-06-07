using JobHunter.API.Models;

namespace JobHunter.API.Services.V3;

public class AnswerGeneratorService
{
   public string GenerateAnswer(
    QuestionType type,
    ResumeKnowledge knowledge)
{
    switch (type)
    {
        case QuestionType.Strengths:
        return
    "My key strengths include analytical thinking, attention to detail, problem-solving, reporting automation, and the ability to transform complex data into actionable business insights.";
        case QuestionType.Weaknesses:
        return
    "I sometimes spend extra time validating reports because I value accuracy, but I have learned to balance quality with deadlines through automation and prioritization.";
    case QuestionType.CareerGoals:
    return
    $"My long-term goal is to grow into a {knowledge.TargetRole} role where I can leverage data analytics, business intelligence, and automation to drive business decisions and create measurable impact.";
    case QuestionType.Achievement:
    return
    "One of my key achievements has been automating recurring reporting processes and creating dashboards that improved reporting accuracy and helped stakeholders make faster data-driven decisions.";
    
        case QuestionType.Skills:

            return
                $"My key skills include {string.Join(", ", knowledge.Skills.Distinct())}.";

        case QuestionType.CurrentRole:

            return
                $"I currently work as {knowledge.OfficialRole}. My work primarily focuses on {knowledge.FunctionalRole}.";

        case QuestionType.Project:

            var project =
                knowledge.Projects.FirstOrDefault();

            if (project == null)
                return "No projects found.";

            return
                $"One of my key projects was {project}.";

        case QuestionType.AboutYourself:

            return
                $"I am currently working as {knowledge.OfficialRole} with {knowledge.ExperienceYears} years of experience in {knowledge.FunctionalRole}. " +
                $"My responsibilities include {string.Join(", ", knowledge.Responsibilities)}. " +
                $"My key skills include {string.Join(", ", knowledge.Skills.Take(8).Distinct())}. " +
                $"I am currently working toward opportunities as a {knowledge.TargetRole}.";

        default:

            return "UNKNOWN";
    }
}
}