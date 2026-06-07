namespace JobHunter.API.Models;

public class PendingQuestion
{
    public int Id { get; set; }

    public string Question { get; set; }
        = string.Empty;

    public string Category { get; set; }
        = string.Empty;

    public string Status { get; set; }
        = "Pending";

    public DateTime CreatedDate { get; set; }
}