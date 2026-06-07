using JobHunter.API.Data;
using JobHunter.API.Models;

namespace JobHunter.API.Services.V5;

public class FieldLearningService
{
    private readonly ApplicationDbContext
        _context;

    public FieldLearningService(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public void SaveLearning(
        string fieldName,
        string fieldType)
    {
        var learning =
            new FieldLearning
            {
                FieldName = fieldName,
                FieldType = fieldType
            };

        _context.FieldLearnings
            .Add(learning);

        _context.SaveChanges();
    }

    public FieldLearning?
        FindLearning(
            string fieldName)
    {
        return _context.FieldLearnings
            .FirstOrDefault(
                x => x.FieldName
                    .ToLower() ==
                    fieldName.ToLower());
    }
}