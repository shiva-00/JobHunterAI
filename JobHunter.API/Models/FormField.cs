namespace JobHunter.API.Models;

public class FormField
{
    public string Label { get; set; }
        = string.Empty;

    public string Selector { get; set; }
        = string.Empty;

    public string ElementType { get; set; }
        = string.Empty;
}