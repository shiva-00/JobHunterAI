namespace JobHunter.API.Models;

public class Resume
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string ResumeText { get; set; } = string.Empty;

    public string ResumeFilePath { get; set; } = string.Empty;

    public DateTime UploadedDate { get; set; } = DateTime.UtcNow;
}