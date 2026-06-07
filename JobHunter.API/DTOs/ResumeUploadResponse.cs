namespace JobHunter.API.DTOs;

public class ResumeUploadResponse
{
    public int ResumeId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}