using Microsoft.AspNetCore.Mvc;
using JobHunter.API.Services.V3;
using JobHunter.API.Data;
using JobHunter.API.Services.V3.Memory;
using JobHunter.API.Services.V4;
using JobHunter.API.Models;
using JobHunter.API.Services.V5;
using Microsoft.Playwright;


namespace JobHunter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AgentController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly AnswerGeneratorService _answerService;
    private readonly ResumeProfileBuilderService _profileBuilder;
    private readonly ResumeKnowledgeService _knowledgeService;
    private readonly QuestionClassifierService _classifier;
    private readonly AnswerMemoryService _memoryService;
    private readonly PendingQuestionService _pendingService;
    private readonly FieldValueResolverService _resolver;
    private readonly FormExtractionService _formExtractor;
    private readonly FieldClassifierService _fieldClassifier;
    private readonly FieldLearningService _fieldLearningService;

public AgentController(
    ApplicationDbContext context,
    ResumeProfileBuilderService profileBuilder,
    ResumeKnowledgeService knowledgeService,
    QuestionClassifierService classifier,
    AnswerMemoryService memoryService,
    PendingQuestionService pendingService,
    FieldClassifierService fieldClassifier,
    FormExtractionService formExtractor,
    FieldValueResolverService resolver,
    FieldLearningService fieldLearningService,
    AnswerGeneratorService answerService)
{
    _context = context;
    _profileBuilder = profileBuilder;
    _knowledgeService = knowledgeService;
    _classifier = classifier;
    _answerService = answerService;
    _memoryService = memoryService;
    _pendingService = pendingService;
    _resolver = resolver;
    _formExtractor = formExtractor;
    _fieldClassifier = fieldClassifier;
    _fieldLearningService =fieldLearningService;
        
}
[HttpGet("extract-form")]
public IActionResult ExtractForm()
{
    var fields =
        _formExtractor.ExtractFields();

    return Ok(fields);
}
[HttpGet("pending")]
public IActionResult Pending()
{
    return Ok(
        _pendingService
            .GetPendingQuestions());
}
[HttpGet("answer-pending")]
public IActionResult AnswerPending(
    int id,
    string answer)
{
    var pending =
        _pendingService
            .GetPendingQuestions()
            .FirstOrDefault(
                x => x.Id == id);

    if (pending == null)
    {
        return NotFound();
    }

    _memoryService.SaveAnswer(
        pending.Question,
        answer,
        pending.Category);

    _pendingService.MarkAnswered(
        id);

    return Ok(
        "Question Learned");
}
[HttpGet("get-answer")]
public IActionResult GetAnswer(
    string category)
{
    var memory =
        _memoryService.FindAnswer(
            category);

    if (memory == null)
    {
        return NotFound(
            "No answer found.");
    }

    return Ok(memory);
}

    [HttpGet("profile")]
public IActionResult Profile()
{
    return Ok(
        _profileBuilder.BuildProfile());
}
[HttpGet("answer")]
public IActionResult Answer(
    string question)
{
    var knowledge =
    _knowledgeService.BuildKnowledge();

var type =
    _classifier.Classify(
        question);

var memory =
    _memoryService.FindAnswerByCategory(
        type.ToString());

if (memory != null)
{
    return Ok(new
    {
        Question = question,
        Source = "Memory",
        Answer = memory.Answer
    });
}


var answer =
    _answerService.GenerateAnswer(
        type,
        knowledge);
if (answer == "UNKNOWN")
{
    _pendingService.SaveQuestion(
        question,
        type.ToString());
}

return Ok(new
{
    Question = question,
    Source = "Knowledge",
    Answer = answer
});
}
[HttpGet("save-answer")]
public IActionResult SaveAnswer(
    string question,
    string answer,
    string category)
{
    _memoryService.SaveAnswer(
        question,
        answer,
        category);

    return Ok(
        "Answer Saved");
}
[HttpGet("knowledge")]
public IActionResult Knowledge()
{
    var knowledge =
        _knowledgeService
            .BuildKnowledge();

    return Ok(knowledge);
}
[HttpGet("debug-resume")]
public IActionResult DebugResume()
{
    var resume =
        _context.Resumes
            .OrderByDescending(x => x.Id)
            .FirstOrDefault();

    return Ok(new
    {
        ResumeText =
            resume?.ResumeText
    });
}
[HttpGet("classify")]
public IActionResult Classify(
    string question)
{
    var result =
        _classifier.Classify(
            question);

    return Ok(new
    {
        Question = question,
        Type = result.ToString()
    });
}
[HttpGet("field-classify")]
public IActionResult FieldClassify(
    string field)
{

    var result =
    _fieldClassifier.Classify(field);

    return Ok(new
    {
        Field = field,
        Type = result.ToString()
    });
}
[HttpGet("resolve-field")]
public IActionResult ResolveField(
    string field)
{
    var fieldType =
    _fieldClassifier
        .Classify(field);

    var value =
        _resolver.Resolve(
            fieldType);

    return Ok(new
    {
        Field = field,
        Type = fieldType.ToString(),
        Value = value
    });
}
[HttpPost("fill-form")]
public IActionResult FillForm(
    List<ApplicationField> fields)
{

    var results =
        new List<object>();

    foreach (var field in fields)
{
    var fieldType =
        _fieldClassifier.Classify(
            field.Label);

    var value =
        _resolver.Resolve(
            fieldType);

    results.Add(new
    {
        Field = field.Label,
        Type = fieldType.ToString(),
        Value = value
    });
}

    return Ok(results);
}
[HttpGet("test-fill")]
public IActionResult TestFill()
{
    var fields = new List<ApplicationField>
    {
        new() { Label = "Current Experience" },
        new() { Label = "Current Designation" },
        new() { Label = "Skills" }
    };

    return FillForm(fields);
}
[HttpGet("fill-extracted-form")]
public IActionResult FillExtractedForm()
{
    var fields =
        _formExtractor.ExtractFields();


    var results =
        new List<object>();

    foreach(var field in fields)
    {
        var type =
    _fieldClassifier.Classify(field);

        var value =
            _resolver.Resolve(type);

        results.Add(new
        {
            Field = field,
            Type = type.ToString(),
            Value = value
        });
    }

    return Ok(results);
}
[HttpGet("extract-real-form")]
public async Task<IActionResult>
    ExtractRealForm()
{
    var fields =
        await _formExtractor
            .ExtractFieldsFromPage(
                "http://localhost:5223/test-form.html");

    return Ok(fields);
}
[HttpGet("analyze-form")]
public async Task<IActionResult>
    AnalyzeForm()
{
    var fields =
        await _formExtractor
            .ExtractFieldsFromPage(
                "http://localhost:5223/test-form.html");

    var results =
        new List<object>();

    foreach(var field in fields)
    {
        var fieldType =
    _fieldClassifier
        .Classify(
            field.Label);

        var value =
            _resolver.Resolve(
                fieldType);

        results.Add(new
        {
            Field = field.Label,
            Selector = field.Selector,
            Type = fieldType.ToString(),
            Value = value
        });
    }

    return Ok(results);
}
[HttpGet("fill-test-form")]
public async Task<IActionResult>
    FillTestForm()
{
    await _formExtractor
        .FillTestForm(
            "http://localhost:5223/test-form.html");

    return Ok(
        "Form Filled");
}
[HttpGet("extract-detailed-form")]
public async Task<IActionResult>
    ExtractDetailedForm()
{
    var fields =
        await _formExtractor
            .ExtractFieldsFromPage(
                "http://localhost:5223/test-form.html");

    return Ok(fields);
}
[HttpGet("test-field-classifier")]
public IActionResult TestFieldClassifier()
{
    var tests = new[]
    {
        "Job Title",
        "Current Position",
        "Joining Availability",
        "How Soon Can You Join?",
        "Technical Skills",
        "Contact Number",
        "Mobile Number",
        "Years Of Experience",
        "Professional Headline",
        "Upload Resume"
    };

    var results =
        tests.Select(x => new
        {
            Field = x,
            Type = _fieldClassifier
                .Classify(x)
                .ToString()
        });

    return Ok(results);
}
[HttpGet("learn-field")]
public IActionResult LearnField(
    string fieldName,
    string fieldType)
{
    _fieldLearningService
        .SaveLearning(
            fieldName,
            fieldType);

    return Ok(
        "Field Learned");
}
[HttpGet("get-field-learning")]
public IActionResult GetFieldLearning(
    string fieldName)
{
    var learning =
        _fieldLearningService
            .FindLearning(
                fieldName);

    return Ok(learning);
}
[HttpGet("extract-job-form")]
public async Task<IActionResult>
    ExtractJobForm()
{
    var fields =
        await _formExtractor
            .ExtractFieldsFromPage(
                "http://localhost:5223/test-job-form.html");

    return Ok(fields);
}
[HttpGet("analyze-job-form")]
public async Task<IActionResult>
    AnalyzeJobForm()
{
    var fields =
        await _formExtractor
            .ExtractFieldsFromPage(
                "http://localhost:5223/test-job-form.html");

    var results =
        new List<object>();

    foreach(var field in fields)
    {
        var fieldType =
            _fieldClassifier
                .Classify(field.Label);

        var value =
            _resolver.Resolve(fieldType);

        results.Add(new
        {
            Field = field.Label,
            Type = fieldType.ToString(),
            Value = value
        });
    }

    return Ok(results);
}
[HttpGet("fill-job-form")]
public async Task<IActionResult>
    FillJobForm()
{
    await _formExtractor
        .FillTestForm(
            "http://localhost:5223/test-job-form.html");

    return Ok(
        "Job Form Filled");
}
[HttpGet("extract-url")]
public async Task<IActionResult>
    ExtractUrl(string url)
{
    var fields =
        await _formExtractor
            .ExtractFieldsFromPage(url);

    return Ok(fields);
}
[HttpGet("debug-url")]
public async Task<IActionResult>
    DebugUrl(string url)
{
    
    using var playwright =
        await Playwright.CreateAsync();

    await using var browser =
        await playwright.Chromium
            .LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

    var page =
        await browser.NewPageAsync();

    await page.GotoAsync(
        url,
        new PageGotoOptions
        {
            WaitUntil =
                WaitUntilState.NetworkIdle
        });
        var firstLabel =
    page.Locator("label").First;
var labelsLocator =
    page.Locator("label");

var count =
    await labelsLocator.CountAsync();

for(int i = 0; i < Math.Min(10, count); i++)
{
    var html =
        await labelsLocator
            .Nth(i)
            .EvaluateAsync<string>(
                "e => e.outerHTML");

    Console.WriteLine(
        $"LABEL {i}: {html}");
}





var inputCount =
    await page.Locator(
        "input, select, textarea")
        .CountAsync();

Console.WriteLine(
    $"Inputs Found: {inputCount}");
    await page.WaitForTimeoutAsync(
        15000);
    var labels =
    await page.Locator("label")
        .AllTextContentsAsync();

Console.WriteLine(
    $"Labels Found: {labels.Count}");

foreach(var label in labels.Take(20))
{
    Console.WriteLine(label);
}

    return Ok("Page Loaded");
}
[HttpGet("analyze-real-form")]
public async Task<IActionResult>
    AnalyzeRealForm(string url)
{
    var fields =
        await _formExtractor
            .ExtractFieldsFromPage(url);

    var results =
        new List<object>();

    foreach(var field in fields)
    {
        var fieldType =
            _fieldClassifier
                .Classify(field.Label);

        var value =
            _resolver.Resolve(fieldType);

        results.Add(new
        {
            Field = field.Label,
            Type = fieldType.ToString(),
            Value = value
        });
    }

    return Ok(results);
}

}