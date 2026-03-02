namespace DotNetIssueHunter;

public static class IssueScorer
{
    public static int Score(Issue issue)
    {
        int score = 50;

        if (issue.Labels.Any(l => l.Equals("good first issue", StringComparison.OrdinalIgnoreCase)))
            score -= 40;

        if (issue.Labels.Any(l => l.Equals("documentation", StringComparison.OrdinalIgnoreCase)))
            score -= 30;

        if (issue.Labels.Any(l => l.Equals("help wanted", StringComparison.OrdinalIgnoreCase)))
            score -= 20;

        if (issue.Labels.Any(l => l.Contains("breaking", StringComparison.OrdinalIgnoreCase)))
            score += 50;

        if (issue.Comments > 5)
            score += 15;

        if ((DateTime.UtcNow - issue.UpdatedAt).TotalDays < 3)
            score += 10;

        if (issue.Body.Contains("exception", StringComparison.OrdinalIgnoreCase) ||
            issue.Body.Contains("bug", StringComparison.OrdinalIgnoreCase) ||
            issue.Body.Contains("error", StringComparison.OrdinalIgnoreCase))
            score -= 10;

        return Math.Clamp(score, 0, 100);
    }
}