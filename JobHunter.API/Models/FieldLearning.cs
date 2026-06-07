namespace JobHunter.API.Models;

public class FieldLearning
{
    public int Id { get; set; }

    public string FieldName { get; set; }
        = string.Empty;

    public string FieldType { get; set; }
        = string.Empty;

    public DateTime CreatedDate { get; set; }
        = DateTime.UtcNow;
}