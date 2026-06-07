namespace JobHunter.API.Models;

public class AnswerMemory
{
    public int Id { get; set; }

    public string Question { get; set; }
        = string.Empty;

    public string Answer { get; set; }
        = string.Empty;

    public string Category { get; set; }
        = string.Empty;

    public DateTime CreatedDate { get; set; }
}