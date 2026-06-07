using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JobHunter.API.Data;
using JobHunter.API.DTOs;
using JobHunter.API.Services;
using JobHunter.API.Models;

namespace JobHunter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly JobMatchService _matchService;
    private readonly ResumeSkillService _skillService;

    public JobController(
        ApplicationDbContext context,
        JobMatchService matchService,
        ResumeSkillService skillService)
    {
        _context = context;
        _matchService = matchService;
        _skillService = skillService;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateJob(JobPosting job)
    {
        await _context.JobPostings.AddAsync(job);
        await _context.SaveChangesAsync();

        return Ok("Job Saved");
    }

    [HttpGet("all/{page}")]
public async Task<IActionResult> GetAllJobs(
    int page = 1)
{
    var jobs =
        await _context.JobPostings
            .OrderByDescending(
                x => x.CreatedDate)
            .Skip((page - 1) * 20)
            .Take(20)
            .ToListAsync();

    return Ok(jobs);
}

    [HttpGet("match")]
    public async Task<IActionResult> MatchJobs()
    {
        var resume = await _context.Resumes
            .OrderByDescending(r => r.Id)
            .FirstOrDefaultAsync();

        if (resume == null)
            return NotFound("Resume not found");

        var resumeSkills =
            _skillService.ExtractSkills(resume.ResumeText);

        var jobs = await _context.JobPostings
    .OrderByDescending(x => x.CreatedDate)
    .ToListAsync();

        var results = new List<JobMatchResult>();

        foreach (var job in jobs)
        {
            var jobSkills = job.Skills
                .Split(',')
                .Select(s => s.Trim())
                .ToList();

            var score = _matchService.CalculateMatch(
                resumeSkills,
                jobSkills);

            string level;

            if (score >= 80)
            {
                level = "High Match";
            }
            else if (score >= 50)
            {
                level = "Medium Match";
            }
            else
            {
                level = "Low Match";
            }

            var missingSkills = jobSkills
                .Where(skill =>
                    !resumeSkills.Any(rs =>
                        rs.Equals(
                            skill,
                            StringComparison.OrdinalIgnoreCase)))
                .ToList();

            results.Add(new JobMatchResult
            {
                JobTitle = job.Title,
                Company = job.Company,
                MatchPercentage = (int)score,
                MissingSkills = missingSkills,
                ApplyUrl = job.ApplyUrl,
                MatchLevel = level
            });
        }

        return Ok(
    results
        .OrderByDescending(x => x.MatchPercentage)
        .ThenByDescending(x => x.JobTitle));
    }

   [HttpGet("newest")]
public async Task<IActionResult> GetNewestJobs()
{
    var jobs = await _context.JobPostings
        .ToListAsync();

    var orderedJobs = jobs
        .OrderBy(x => GetPostedDays(x.PostedDateText))
        .ThenByDescending(x => x.CreatedDate)
        .Take(50)
        .ToList();

    return Ok(orderedJobs);
}
[HttpGet("posted/{days}")]
public async Task<IActionResult> GetJobsByDays(
    int days)
{
    var jobs =
        await _context.JobPostings
            .ToListAsync();

    var result =
        jobs.Where(x =>
            GetPostedDays(x.PostedDateText)
                <= days * 1440)
        .ToList();

    return Ok(result);
}

private int GetPostedDays(string postedDate)
{
    if (string.IsNullOrWhiteSpace(postedDate))
        return int.MaxValue;

    postedDate = postedDate.ToLower();

    var match = System.Text.RegularExpressions.Regex.Match(
        postedDate,
        @"(\d+)");

    if (!match.Success)
        return int.MaxValue;

    int value = int.Parse(match.Groups[1].Value);

    if (postedDate.Contains("minute"))
        return value;

    if (postedDate.Contains("hour"))
        return value * 60;

    if (postedDate.Contains("day"))
        return value * 60 * 24;

    if (postedDate.Contains("week"))
        return value * 60 * 24 * 7;

    if (postedDate.Contains("month"))
        return value * 60 * 24 * 30;

    return int.MaxValue;
}

[HttpGet("latest-import")]
public async Task<IActionResult> LatestImport()
{
   var jobs = await _context.JobPostings
    .OrderByDescending(x => x.CreatedDate)
    .Take(20)
    .ToListAsync();

jobs = jobs
    .OrderBy(x => GetPostedDays(x.PostedDateText))
    .ToList();

return Ok(jobs);
}

}