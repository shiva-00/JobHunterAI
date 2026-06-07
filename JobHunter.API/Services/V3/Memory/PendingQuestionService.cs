using JobHunter.API.Data;
using JobHunter.API.Models;

namespace JobHunter.API.Services.V3.Memory;

public class PendingQuestionService
{
    private readonly ApplicationDbContext
        _context;

    public PendingQuestionService(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public void SaveQuestion(
        string question,
        string category)
    {
        var pending =
            new PendingQuestion
            {
                Question = question,
                Category = category,
                Status = "Pending",
                CreatedDate =
                    DateTime.UtcNow
            };

        _context.PendingQuestions
            .Add(pending);

        _context.SaveChanges();
    }
public void MarkAnswered(
    int id)
{
    var question =
        _context.PendingQuestions
            .FirstOrDefault(
                x => x.Id == id);

    if(question == null)
        return;

    question.Status =
        "Answered";

    _context.SaveChanges();
}
    public List<PendingQuestion>
        GetPendingQuestions()
    {
        return _context.PendingQuestions
            .Where(x =>
                x.Status == "Pending")
            .ToList();
    }

}