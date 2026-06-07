using Microsoft.AspNetCore.Mvc;
using JobHunter.API.Data;
using JobHunter.API.Models;
using JobHunter.API.DTOs;
using JobHunter.API.Services;
using UglyToad.PdfPig;

namespace JobHunter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResumeController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    private readonly ResumeSkillService _skillService;

    public ResumeController(
        ApplicationDbContext context,
        ResumeSkillService skillService)
    {
        _context = context;
        _skillService = skillService;
    }

    [HttpGet("debug")]
    public IActionResult Debug()
    {
        var resume = _context.Resumes
            .OrderByDescending(r => r.Id)
            .FirstOrDefault();

        return Ok(new
        {
            ResumeText = resume?.ResumeText
        });
    }
    [HttpGet("skills")]
    public IActionResult GetSkills()
    {
        var resume = _context.Resumes
            .OrderByDescending(r => r.Id)
            .FirstOrDefault();

        if (resume == null)
            return NotFound("No resume found.");

        var skills =
            _skillService.ExtractSkills(resume.ResumeText);

        return Ok(skills);
    }

    [HttpGet("analyze")]
    public IActionResult AnalyzeResume()
    {
        var resume = _context.Resumes
            .OrderByDescending(r => r.Id)
            .FirstOrDefault();

        if (resume == null)
            return NotFound("No resume found");

        var skills =
            _skillService.ExtractSkills(resume.ResumeText);

        var trendingSkills = new List<string>
        {
            "Azure",
            "Snowflake",
            "Spark",
            "Tableau",
            "AWS",
            "Databricks"
        };

        var missingSkills = trendingSkills
            .Where(skill =>
                !skills.Any(s =>
                    s.Equals(skill,
                        StringComparison.OrdinalIgnoreCase)))
            .ToList();

        int score = Math.Min(
            100,
            skills.Count * 8);

        string role = "General Analyst";

        if (skills.Contains("Power BI")
            && skills.Contains("SQL"))
        {
            role = "Data Analyst";
        }

        if (skills.Contains("Power BI")
            && skills.Contains("DAX"))
        {
            role = "Power BI Developer";
        }

        return Ok(new ResumeAnalysisResult
        {
            ResumeScore = score,
            SkillsFound = skills,
            MissingSkills = missingSkills,
            SuggestedRole = role
        });
    }

    [HttpGet("loadrealresume")]
    public async Task<IActionResult> LoadRealResume()
    {
        var resume = _context.Resumes
            .OrderByDescending(r => r.Id)
            .FirstOrDefault();

        if (resume == null)
            return NotFound();

        resume.ResumeText = @"
    SQL
    Power BI
    Python
    Pandas
    NumPy
    Excel
    DAX
    Power Query
    Git
    PostgreSQL
    MySQL
    Oracle
    Data Modeling
    Operations Analytics
    MIS Reporting
    ";

        await _context.SaveChangesAsync();

        return Ok("Real Resume Loaded");
    }
    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok("Resume Controller Working");
    }
    [HttpGet("create")]
    public async Task<IActionResult> CreateResume()
    {
        var resume = new Resume
        {
            UserId = 1,
            ResumeFilePath = "Test.pdf",
            ResumeText = "Sample Resume",
            UploadedDate = DateTime.UtcNow
        };

        _context.Resumes.Add(resume);

        await _context.SaveChangesAsync();

        return Ok("Resume Saved");
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadResume(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded.");

        var uploadsFolder = Path.Combine(
            Directory.GetCurrentDirectory(),
            "Uploads");

        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        var filePath = Path.Combine(
            uploadsFolder,
            file.FileName);

        using (var stream = new FileStream(
            filePath,
            FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        string extractedText = "";

        using (PdfDocument document = PdfDocument.Open(filePath))
        {
            foreach (var page in document.GetPages())
            {
                extractedText += page.Text + Environment.NewLine;
            }
        }

        var resume = new Resume
        {
            UserId = 1,
            ResumeFilePath = filePath,
            ResumeText = extractedText,
            UploadedDate = DateTime.UtcNow
        };

        _context.Resumes.Add(resume);

        await _context.SaveChangesAsync();

        return Ok(new ResumeUploadResponse
        {
            ResumeId = resume.Id,
            FileName = file.FileName,
            Message = "Resume uploaded successfully"
        });
    }
    [HttpGet("all")]
    public IActionResult GetAll()
    {
        return Ok(_context.Resumes.ToList());
    }
}