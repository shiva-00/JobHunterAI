namespace JobHunter.API.Services.V3;

public class AnswerLibraryService
{
    public Dictionary<string, string>
        GetAnswers()
    {
        return new()
        {
            {
                "Tell me about yourself",
                "I have 2+ years of experience in MIS Reporting, SQL, Excel and Power BI."
            },

            {
                "Notice Period",
                "Immediate"
            },

            {
                "Current Role",
                "MIS Executive"
            }
        };
    }
}