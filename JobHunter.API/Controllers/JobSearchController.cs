using Microsoft.AspNetCore.Mvc;
using JobHunter.API.Data;
using JobHunter.API.Services;
using JobHunter.API.DTOs;
using JobHunter.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Playwright;

namespace JobHunter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobSearchController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ResumeSkillService _skillService;
    private readonly SearchKeywordGeneratorService _keywordService;
    private readonly PlaywrightJobSearchService _playwrightService;
    private readonly JobMatchingService _matchingService;

    public JobSearchController(
        ApplicationDbContext context,
        ResumeSkillService skillService,
        SearchKeywordGeneratorService keywordService,
        JobMatchingService matchingService,
        PlaywrightJobSearchService playwrightService)
    {
        _context = context;
        _skillService = skillService;
        _keywordService = keywordService;
        _playwrightService = playwrightService;
        _matchingService = matchingService;
    }

    [HttpGet("keywords")]
    public IActionResult GenerateKeywords()
    {
        var resume = _context.Resumes
            .OrderByDescending(r => r.Id)
            .FirstOrDefault();

        if (resume == null)
            return NotFound("Resume not found");

        var skills =
            _skillService.ExtractSkills(
                resume.ResumeText);

        var keywords =
            _keywordService.GenerateKeywords(
                skills);

        return Ok(new SearchKeywordResult
        {
            Skills = skills,
            SearchKeywords = keywords
        });
    }

    [HttpGet("importjobs")]
    public async Task<IActionResult> ImportJobs()
    {
        int maxJobsToImport = 20;
        var resume = _context.Resumes
            .OrderByDescending(r => r.Id)
            .FirstOrDefault();

        if (resume == null)
            return NotFound("Resume not found");

        var skills =
            _skillService.ExtractSkills(
                resume.ResumeText);

        var keywords =
            _keywordService.GenerateKeywords(
                skills);

        int importedCount = 0;
        var existingUrls =
    _context.JobPostings
        .Select(x => x.ApplyUrl)
        .ToHashSet();
        Console.WriteLine("Starting Import...");
        foreach (var keyword in keywords.Take(10))
        {
            Console.WriteLine($"Searching keyword: {keyword}");
            var jobs =
                await _playwrightService.SearchJobs(
                    keyword);
            Console.WriteLine($"Found {jobs.Count} jobs");

            foreach (var job in jobs)
            {
                if (importedCount >= maxJobsToImport)
                    {
                        break;
                    }
                bool exists =
    existingUrls.Contains(
        job.Url);

                if (exists)
                    continue;
                
            Console.WriteLine($"Opening Job: {job.Title}");
              //var extractedSkills =
    //await _playwrightService
        //.ExtractSkills(job.Url);

    //var postedDate =
    //await _playwrightService
        //.ExtractPostedDate(job.Url);
    
    var extractedSkills =
    await _playwrightService
        .ExtractSkills(job.Url);

var postedDate =
    await _playwrightService
        .ExtractPostedDate(job.Url);


Console.WriteLine(
    $"JOB: {job.Title}");

Console.WriteLine(
    $"SKILLS: {string.Join(", ", extractedSkills)}");

_context.JobPostings.Add(
    new JobPosting
    {
        
        Title = job.Title,
        Company = "Foundit",
        Skills = string.Join(
            ", ",
            extractedSkills),
        ApplyUrl = job.Url,
        CreatedDate = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
    DateTime.UtcNow,
    "India Standard Time"),
        PostedDateText = postedDate,
    });
    existingUrls.Add(job.Url);

                importedCount++;
            }
            if (importedCount >= maxJobsToImport)
    {
        break;
    }

        }
        

        await _context.SaveChangesAsync();

        return Ok(new
        {
            ImportedJobs = importedCount
        });
    }
    
    [HttpGet("inspectjob")]
public async Task<IActionResult> InspectJob()
{
    var jobUrl =
        "https://www.foundit.in/job/data-analyst-sql-power-bi-innover-digital-bengaluru-bangalore-54503602";

    var result =
        await _playwrightService
            .InspectJob(jobUrl);

    return Ok(result);
}

    [HttpGet("test")]
    public async Task<IActionResult> TestSearch()
    {
        var results =
            await _playwrightService.SearchJobs(
                "SQL Power BI");

        return Ok(results);
        
    }
    [HttpGet("debug")]
public async Task<IActionResult> Debug()
{
    using var playwright =
        await Playwright.CreateAsync();

    await using var browser =
        await playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions
            {
                Headless = false
            });

    var page =
        await browser.NewPageAsync();

    await page.GotoAsync(
        "https://www.foundit.in/search/mis-executive-jobs?query=mis%20executive");

    await page.WaitForTimeoutAsync(10000);

    var body =
        await page.Locator("body")
            .InnerTextAsync();

    return Content(body);
}

    [HttpGet("clearfoundit")]
public IActionResult ClearFoundit()
{
    var jobs = _context.JobPostings
        .Where(x => x.Company == "Foundit")
        .ToList();

    _context.JobPostings.RemoveRange(jobs);
    _context.SaveChanges();

    return Ok($"{jobs.Count} jobs deleted");
}

[HttpGet("matchjobs")]
public IActionResult MatchJobs()
{
    var resume = _context.Resumes
        .OrderByDescending(r => r.Id)
        .FirstOrDefault();

    if (resume == null)
        return NotFound("Resume not found");

    var resumeSkills =
        _skillService.ExtractSkills(
            resume.ResumeText);
    resumeSkills.AddRange(
    new List<string>
    {
        "Data Analysis",
        "Data Analytics",
        "Business Analytics",
        "Business Intelligence",
        "MIS Reporting",
        "Reporting",
        "Dashboard Development",
        "Data Visualization",
        "KPI Reporting",
        "Data Cleaning",
        "Data Transformation",
        "Data Validation",
        "Data Interpretation",
        "Trend Analysis",
        "Root Cause Analysis",
        "Performance Analysis",
        "Statistical Analysis",
        "ETL",
        "Report Automation",
        "Advanced Excel",
        "Power BI Desktop",
        "Power BI Service",
        "Interactive Dashboards",
        "Requirements Gathering",
        "Process Improvement",
        "Stakeholder Management"
    });

resumeSkills =
    resumeSkills
        .Distinct(
            StringComparer.OrdinalIgnoreCase)
        .ToList();

    var results =
        new List<JobMatchResult>();

    var jobs =
        _context.JobPostings.ToList();

    foreach (var job in jobs)
    {
        var jobSkills =
            job.Skills
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();

        var matchPercentage =
            _matchingService
                .CalculateMatchPercentage(
                    resumeSkills,
                    jobSkills);
        string matchLevel = "";

if (matchPercentage >= 90)
    matchLevel = "Excellent";

else if (matchPercentage >= 70)
    matchLevel = "Good";

else if (matchPercentage >= 50)
    matchLevel = "Average";

else
    matchLevel = "Low";

        var missingSkills =
            _matchingService
                .GetMissingSkills(
                    resumeSkills,
                    jobSkills);
        var isApplied =
    _context.AppliedJobs.Any(x =>
        x.ApplyUrl == job.ApplyUrl);

        results.Add(
    new JobMatchResult
    {
        JobTitle = job.Title,
        Company = job.Company,
        MatchPercentage = matchPercentage,
        MissingSkills = missingSkills,
        ApplyUrl = job.ApplyUrl,
        MatchLevel = matchLevel,
        IsApplied = isApplied
    });
    }
    results = results
    .GroupBy(x => new
    {
        x.JobTitle,
        x.Company
    })
    .Select(g => g.First())
    .ToList();
   return Ok(
    results
        .OrderByDescending(x => x.MatchPercentage)
        .ToList());
}
    [HttpGet("testskills")]
public async Task<IActionResult> TestSkills()
{
    var skills =
        await _playwrightService.ExtractSkills(
            "https://www.foundit.in/job/data-analyst-sql-power-bi-innover-digital-bengaluru-bangalore-54503602");

    return Ok(skills);
}
[HttpGet("debugskills")]
public IActionResult DebugSkills()
{
    return Ok(
        _context.JobPostings
            .Select(x => new
            {
                x.Title,
                x.Skills
            })
            .Take(10)
            .ToList());
}
[HttpGet("latestresume")]
public IActionResult LatestResume()
{
    var resume = _context.Resumes
        .OrderByDescending(x => x.Id)
        .FirstOrDefault();

    return Ok(resume);
}
[HttpGet("stats")]
public IActionResult GetStats()
{
    var totalJobs =
        _context.JobPostings.Count();

    var todayJobs =
        _context.JobPostings.Count(
            x => x.CreatedDate.Date ==
                 DateTime.UtcNow.Date);

    return Ok(new
    {
        TotalJobs = totalJobs,
        TodayJobs = todayJobs
    });
}
[HttpPost("apply")]
public async Task<IActionResult> MarkApplied(
    [FromBody] string jobUrl)
{
    bool exists =
        await _context.AppliedJobs
            .AnyAsync(x =>
                x.ApplyUrl == jobUrl);

    if (exists)
        return Ok("Already Applied");

    _context.AppliedJobs.Add(
        new AppliedJob
        {
            ApplyUrl = jobUrl,
            AppliedDate = DateTime.UtcNow
        });

    await _context.SaveChangesAsync();

    return Ok("Marked Applied");
}
[HttpGet("debugurls")]
public IActionResult DebugUrls()
{
    return Ok(
        _context.JobPostings
            .Select(x => new
            {
                x.Title,
                x.ApplyUrl
            })
            .Take(20)
            .ToList());
}
[HttpGet("deletefakejobs")]
public async Task<IActionResult> DeleteFakeJobs()
{
    var jobs = _context.JobPostings
        .Where(x =>
            x.Company == "ABC Company" ||
            x.Company == "XYZ Tech" ||
            x.Company == "Microsoft");

    _context.JobPostings.RemoveRange(jobs);

    await _context.SaveChangesAsync();

    return Ok("Deleted");
}
[HttpPost("markapplied")]
public async Task<IActionResult> MarkApplied(
    [FromBody] AppliedJob job)
{
    bool exists =
        await _context.AppliedJobs.AnyAsync(
            x => x.ApplyUrl == job.ApplyUrl);

    if (exists)
        return Ok("Already Applied");

    job.AppliedDate = DateTime.UtcNow;

    _context.AppliedJobs.Add(job);

    await _context.SaveChangesAsync();

    return Ok("Marked Applied");
}
[HttpGet("appliedjobs")]
public IActionResult GetAppliedJobs()
{
    var jobs =
        _context.AppliedJobs
            .OrderByDescending(
                x => x.AppliedDate)
            .ToList();

    return Ok(jobs);
}
[HttpGet("alljobs")]
public IActionResult GetAllJobs()
{
    var jobs =
        _context.JobPostings
            .OrderByDescending(
                x => x.CreatedDate)
            .ToList();

    return Ok(jobs);
}
[HttpGet("checkposteddate")]
public IActionResult CheckPostedDate()
{
    return Ok(
        _context.JobPostings
            .OrderByDescending(x => x.Id)
            .Take(10)
            .Select(x => new
            {
                x.Title,
                x.PostedDateText
            })
            .ToList());
}
[HttpGet("testjob")]
public async Task<IActionResult> TestJob()
{
    var result =
        await _playwrightService.InspectJob(
            "https://www.foundit.in/job/data-analyst-sql-power-bi-innover-digital-bengaluru-bangalore-54503602");

    return Ok(result);
}
[HttpGet("testinspect")]
public async Task<IActionResult> TestInspect()
{
    var result = await _playwrightService.InspectJob(
        "https://www.foundit.in/job/data-analyst-sql-power-bi-innover-digital-bengaluru-bangalore-54503602");

    return Ok(result);
}
[HttpGet("testdate")]
public async Task<IActionResult> TestDate()
{
    var result =
        await _playwrightService.ExtractPostedDate(
            "https://www.foundit.in/job/data-analyst-sql-power-bi-innover-digital-bengaluru-bangalore-54503602");

    return Ok(result);
}

}