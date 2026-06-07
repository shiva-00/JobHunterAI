using Microsoft.Playwright;
using JobHunter.API.DTOs;
namespace JobHunter.API.Services;

public class PlaywrightJobSearchService
{
   public async Task<List<ScrapedJobDto>> SearchJobs(string keyword)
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

    Console.WriteLine(
        $"Searching: {keyword}");

    await page.GotoAsync(
    "https://www.foundit.in",
    new PageGotoOptions
    {
        WaitUntil = WaitUntilState.DOMContentLoaded,
        Timeout = 60000
    });

    await page.WaitForLoadStateAsync(
    LoadState.DOMContentLoaded);

    var searchBox =
        page.GetByPlaceholder(
            "Search by Skills, Company or Job Title");

    await searchBox.ClickAsync();

    await searchBox.FillAsync(
        keyword);

    Console.WriteLine(
        "Keyword entered");

    await page.ClickAsync(
        "button:has-text('Search')");

    Console.WriteLine(
        "Search clicked");

    await page.WaitForTimeoutAsync(8000);

var debugLinks =
    await page.Locator("a").AllAsync();

foreach (var link in debugLinks)
{
    try
    {
        var href =
            await link.GetAttributeAsync("href");

        var text =
            await link.InnerTextAsync();

        if (!string.IsNullOrWhiteSpace(href)
            &&
            href.Contains("/job/"))
        {
            Console.WriteLine("===============");
            Console.WriteLine($"TITLE: {text}");
            Console.WriteLine($"URL: {href}");
            Console.WriteLine("===============");

            break;
        }
    }
    catch
    {
    }
}

Console.WriteLine(
    $"Current URL: {page.Url}");
    var links =
        await page.Locator("a")
            .AllAsync();

    var results =
        new List<ScrapedJobDto>();

    foreach (var link in links)
    {
        try
        {
            var text =
                await link.InnerTextAsync();

            var href =
                await link.GetAttributeAsync(
                    "href");

            if (!string.IsNullOrWhiteSpace(text)
                &&
                !string.IsNullOrWhiteSpace(href)
                &&
                href.Contains("/job/"))
            {
                results.Add(
                    new ScrapedJobDto
                    {
                        Title = text,
                        Url = href
                    });
            }
        }
        catch
        {
        }
    }

    Console.WriteLine(
        $"Found {results.Count} jobs");

    return results
        .DistinctBy(x => x.Url)
        .Take(20)
        .ToList();
}
    public async Task<object> InspectJob(string jobUrl)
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
    await page.SetExtraHTTPHeadersAsync(
    new Dictionary<string, string>
    {
        ["User-Agent"] =
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/137.0.0.0 Safari/537.36"
    });

    await page.GotoAsync(jobUrl);

    await page.WaitForTimeoutAsync(5000);

    var bodyText =
        await page.Locator("body")
            .InnerTextAsync();

    return new
    {
        Url = page.Url,
        Title = await page.TitleAsync(),
        BodyText = bodyText
    };
}

public async Task<List<string>> ExtractSkills(string jobUrl)
{
    using var playwright =
        await Playwright.CreateAsync();

    await using var browser =
        await playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions
            {
                Headless = true
            });

    var page =
        await browser.NewPageAsync();

    await page.GotoAsync(jobUrl);

    await page.WaitForLoadStateAsync(
    LoadState.NetworkIdle);

    var bodyText =
        await page.Locator("body")
            .InnerTextAsync();

    var knownSkills = new List<string>
{
    "SQL",
    "Power BI",
    "Excel",
    "Python",
    "Pandas",
    "NumPy",
    "DAX",
    "Power Query",
    "Power Automate",
    "PySpark",
    "Tableau",
    "Looker",
    "Git",
    "PostgreSQL",
    "MySQL",
    "Oracle",
    "Alteryx",
    "Microsoft Dataverse",

    // Data Analyst
    "ETL",
    "Data Analysis",
    "Data Visualization",
    "Statistics",
    "Machine Learning",

    // BI
    "Power BI Service",
    "Power BI Desktop",

    // Database
    "SQL Server",
    "Snowflake",

    // Cloud
    "Azure",
    "AWS",
    "GCP"
};

    var foundSkills = new List<string>();

    foreach (var skill in knownSkills)
    {
        if (bodyText.Contains(
            skill,
            StringComparison.OrdinalIgnoreCase))
        {
            foundSkills.Add(skill);
        }
    }

Console.WriteLine("================================");
Console.WriteLine($"URL: {jobUrl}");
Console.WriteLine("FOUND SKILLS:");

foreach (var skill in foundSkills)
{
    Console.WriteLine(skill);
}
    return foundSkills;
}
public async Task<string> ExtractPostedDate(
    string jobUrl)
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

    await page.GotoAsync(jobUrl);

    await page.WaitForTimeoutAsync(5000);

    var bodyText =
        await page.Locator("body")
            .InnerTextAsync();

    var match =
        System.Text.RegularExpressions.Regex.Match(
            bodyText,
            @"Posted\s+\d+\s+(day|days|hour|hours|minute|minutes)\s+ago",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

    if (match.Success)
    {
        return match.Value;
    }

    return "Unknown";
}
}