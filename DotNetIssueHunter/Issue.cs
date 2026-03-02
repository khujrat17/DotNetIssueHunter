namespace DotNetIssueHunter;

public class Issue
{
    public string Title { get; set; } = "";
    public string Url { get; set; } = "";
    public List<string> Labels { get; set; } = new();
    public int Comments { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string Body { get; set; } = "";
}