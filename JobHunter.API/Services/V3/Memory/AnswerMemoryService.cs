using JobHunter.API.Data;
using JobHunter.API.Models;

namespace JobHunter.API.Services.V3.Memory;

public class AnswerMemoryService
{
    private readonly ApplicationDbContext
        _context;

    public AnswerMemoryService(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public void SaveAnswer(
        string question,
        string answer,
        string category)
    {
        var memory =
            new AnswerMemory
            {
                Question = question,
                Answer = answer,
                Category = category,
                CreatedDate =
                    DateTime.UtcNow
            };

        _context.AnswerMemories.Add(
            memory);

        _context.SaveChanges();
    }
    public AnswerMemory? FindAnswerByCategory(
    string category)
{
    return _context.AnswerMemories
        .OrderByDescending(x =>
            x.CreatedDate)
        .FirstOrDefault(x =>
            x.Category == category);
}

    public AnswerMemory? FindAnswer(
        string category)
    {
        return _context.AnswerMemories
            .OrderByDescending(x =>
                x.CreatedDate)
            .FirstOrDefault(x =>
                x.Category == category);
    }
}