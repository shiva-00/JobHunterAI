namespace JobHunter.API.Services.V3;

public class QuestionClassifierService
{
    public QuestionType Classify(
        string question)
    {
        question =
            question.ToLower();

        if (question.Contains(
            "tell me about yourself")
            ||
            question.Contains(
                "introduce yourself"))
        {
            return
                QuestionType.AboutYourself;
        }

        if (question.Contains(
            "skill"))
        {
            return
                QuestionType.Skills;
        }

        if (question.Contains(
            "project"))
        {
            return
                QuestionType.Project;
        }

        if (question.Contains(
            "current role")
            ||
            question.Contains(
                "current designation"))
        {
            return
                QuestionType.CurrentRole;
        }

        if (question.Contains(
            "notice period"))
        {
            return
                QuestionType.NoticePeriod;
        }
        if (question.Contains("challenge")
            || question.Contains("difficult situation")
            || question.Contains("obstacle")
            || question.Contains("problem you solved"))
            {
                return QuestionType.Challenge;
            }
            if (question.Contains("achievement")
    || question.Contains("accomplishment")
    || question.Contains("proud of"))
{
    return QuestionType.Achievement;
}
if (question.Contains("strength"))
{
    return QuestionType.Strengths;
}
if (question.Contains("weakness"))
{
    return QuestionType.Weaknesses;
}
if (question.Contains("career goal")
    || question.Contains("future goal")
    || question.Contains("where do you see yourself"))
{
    return QuestionType.CareerGoals;
}
        return QuestionType.Unknown;
    }
}