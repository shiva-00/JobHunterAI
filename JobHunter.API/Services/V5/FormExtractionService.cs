using Microsoft.Playwright;
using JobHunter.API.Services.V4;
using JobHunter.API.Models;
namespace JobHunter.API.Services.V5;

public class FormExtractionService
{
    private readonly FieldClassifierService _classifier;

private readonly FieldValueResolverService _resolver;

public FormExtractionService(
    FieldClassifierService classifier,
    FieldValueResolverService resolver)
{
    _classifier = classifier;
    _resolver = resolver;
}
    public List<string> ExtractFields()
    {
        return new List<string>
        {
            "Full Name",
            "Email Address",
            "Mobile Number",
            "Current Experience",
            "Current Designation",
            "Skills"
        };
    }

    public async Task<List<FormField>>
    ExtractFieldsFromPage(
        string url)
{
    var results =
        new List<FormField>();

    using var playwright =
        await Playwright.CreateAsync();

    await using var browser =
        await playwright.Chromium
            .LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = true
                });

    var page =
        await browser.NewPageAsync();

await page.GotoAsync(
    url,
    new PageGotoOptions
    {
        WaitUntil = WaitUntilState.NetworkIdle
    });
    await page.WaitForTimeoutAsync(
    5000);
    var labels =
        await page.Locator("label")
            .AllAsync();

    foreach(var label in labels)
    {
        var text =
            await label.TextContentAsync();

    text = text?
        .Replace("*", "")
        .Trim();

    if(string.IsNullOrWhiteSpace(text))
    {
        continue;
    }

    if(text.Contains("required") ||
       text.Contains("less than") ||
       text.Contains("greater than"))
    {
        continue;
    }
        var forAttribute =
    await label.GetAttributeAsync("for");

if(!string.IsNullOrEmpty(forAttribute))
{
    Console.WriteLine(
    $"FOUND FIELD: {text} -> #{forAttribute}");
    results.Add(
        new FormField
        {
            Label = text ?? "",
            Selector = $"#{forAttribute}",
            ElementType = "input"
        });

    continue;
}
      var input =
    label.Locator(
        "input, select, textarea");

if(await input.CountAsync() == 0)
{
    continue;
}

        var id =
    await input.GetAttributeAsync(
        "id");
    if(string.IsNullOrEmpty(id))
{
    continue;
}

var tagName =
    await input.EvaluateAsync<string>(
        "element => element.tagName");
var inputType =
    await input.GetAttributeAsync(
        "type");
if(inputType == "radio")
{
    continue;
}

string elementType;

if (inputType == "checkbox")
{
    elementType = "checkbox";
}
else if (inputType == "file")
{
    elementType = "file";
}
else
{
    elementType = tagName.ToLower();
}

results.Add(
    new FormField
    {
        Label = text ?? "",
        Selector = $"#{id}",
        ElementType = elementType
    });
    }
    var radios =
    await page.Locator(
        "input[type='radio']")
        .AllAsync();

foreach(var radio in radios)
{
    var id =
        await radio.GetAttributeAsync(
            "id");

    var name =
        await radio.GetAttributeAsync(
            "name");

    results.Add(
        new FormField
        {
            Label = name ?? "Radio",
            Selector = $"#{id}",
            ElementType = "radio"
        });
}

    return results;
}
public async Task FillTestForm(
    string url)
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

await page.GotoAsync(url);

var fields =
    await ExtractFieldsFromPage(
        url);

foreach(var field in fields)
{
    var fieldType =
        _classifier.Classify(
            field.Label);

    var value =
        _resolver.Resolve(
            fieldType);

    switch(field.ElementType)
{
    case "input":
    case "textarea":

        await page.FillAsync(
            field.Selector,
            value);

        break;
    case "file":

Console.WriteLine(
    $"Resume Path: {value}");
    await page.SetInputFilesAsync(
        field.Selector,
        value);

    break;

    case "select":

        await page.SelectOptionAsync(
            field.Selector,
            value);

        break;
    case "radio":

    if(value == "Yes" &&
       field.Selector == "#workyes")
    {
        await page.CheckAsync(
            field.Selector);
    }

    break;
    case "checkbox":

    await page.CheckAsync(
        field.Selector);

    break;
}
}
    
   await page.ScreenshotAsync(
    new PageScreenshotOptions
    {
        Path = @"D:\Project\Jobhunter\JobHunter.API\Screenshots\filled-form.png"
    });

await page.WaitForTimeoutAsync(
    10000);
    }

public async Task DebugUrl(
    string url)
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

    await page.WaitForTimeoutAsync(
        30000);
}
}