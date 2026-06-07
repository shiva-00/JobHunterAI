namespace JobHunter.API.Models;

public class MatchScore
{
    public int Id { get; set; }

    public int JobId { get; set; }

    public double Score { get; set; }

    public string Reason { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}