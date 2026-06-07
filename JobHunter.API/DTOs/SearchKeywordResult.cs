namespace JobHunter.API.DTOs;

public class SearchKeywordResult
{
    public List<string> Skills { get; set; } = new();

    public List<string> SearchKeywords { get; set; } = new();
}