namespace JobHunter.API.Services.V3;

public class QuestionDetectionService
{
    public string DetectType(
        string question)
    {
        question =
            question.ToLower();

        if (question.Contains("notice"))
            return "NoticePeriod";

        if (question.Contains("yourself"))
            return "AboutYourself";

        if (question.Contains("current role"))
            return "CurrentRole";

        return "Unknown";
    }
}