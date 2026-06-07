using Microsoft.AspNetCore.Mvc;
using JobHunter.API.Services.V2;
using JobHunter.API.Data;
using JobHunter.API.Services;
namespace JobHunter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SmartSearchController
    : ControllerBase
{
    private readonly ApplicationDbContext
    _context;

private readonly ResumeSkillService
    _skillService;

private readonly ResumeProfileService
    _profileService;

private readonly DynamicKeywordService
    _keywordService;
private readonly PlaywrightJobSearchService
    _playwrightService;

public SmartSearchController(
    ApplicationDbContext context,
    ResumeSkillService skillService,
    ResumeProfileService profileService,
    PlaywrightJobSearchService playwrightService,
    DynamicKeywordService keywordService)
{
    _context = context;

    _skillService = skillService;

    _profileService = profileService;

    _keywordService = keywordService;
    _playwrightService = playwrightService;
}

    [HttpGet("test")]
public IActionResult Test()
{
    var resume =
        _context.Resumes
            .OrderByDescending(
                x => x.Id)
            .FirstOrDefault();

    if (resume == null)
    {
        return NotFound(
            "No Resume Found");
    }

    var skills =
        _skillService.ExtractSkills(
            resume.ResumeText);

    var profile =
        _profileService.BuildProfile(
            resume.ResumeText,
            skills);

    var keywords =
        _keywordService
            .GenerateKeywords(
                profile);

    return Ok(new
    {
        profile.Role,
        profile.Skills,
        Keywords = keywords
    });
}
[HttpGet("search")]
public async Task<IActionResult> Search()
{
    var resume =
        _context.Resumes
            .OrderByDescending(
                x => x.Id)
            .FirstOrDefault();

    if (resume == null)
    {
        return NotFound(
            "No Resume Found");
    }

    var skills =
        _skillService.ExtractSkills(
            resume.ResumeText);

    var profile =
        _profileService.BuildProfile(
            resume.ResumeText,
            skills);

    var keywords =
        _keywordService.GenerateKeywords(
            profile);

    var results =
        new List<object>();

   foreach (var keyword in keywords)
{
    var jobs =
        await _playwrightService
            .SearchJobs(keyword);

    results.Add(new
    {
        Keyword = keyword,
        Count = jobs.Count
    });

    }

    return Ok(results);
}
}