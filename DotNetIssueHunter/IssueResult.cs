namespace DotNetIssueHunter;

public record IssueResult(
    string Repo,
    string Title,
    int Score,
    string Url
);