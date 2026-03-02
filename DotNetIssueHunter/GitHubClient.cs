using System.Net.Http.Headers;
using System.Text.Json;

namespace DotNetIssueHunter;

public static class GitHubClient
{
    private static readonly HttpClient client = new();

    static GitHubClient()
    {
        client.DefaultRequestHeaders.UserAgent.Add(
            new ProductInfoHeaderValue("DotNetIssueHunter", "1.0"));

        var token = Environment.GetEnvironmentVariable("GITHUB_TOKEN");
        if (!string.IsNullOrWhiteSpace(token))
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
    }

    public static async Task<string> RawGet(string url)
    {
        return await client.GetStringAsync(url);
    }

    public static async Task<List<Issue>> GetIssues(string repo)
    {
        var url = $"https://api.github.com/repos/{repo}/issues?state=open&per_page=30";
        var json = await client.GetStringAsync(url);
        var doc = JsonDocument.Parse(json);

        var list = new List<Issue>();

        foreach (var i in doc.RootElement.EnumerateArray())
        {
            if (i.TryGetProperty("pull_request", out _))
                continue;

            list.Add(new Issue
            {
                Title = i.GetProperty("title").GetString()!,
                Url = i.GetProperty("html_url").GetString()!,
                Labels = i.GetProperty("labels")
                    .EnumerateArray()
                    .Select(l => l.GetProperty("name").GetString()!)
                    .ToList(),
                Comments = i.GetProperty("comments").GetInt32(),
                UpdatedAt = i.GetProperty("updated_at").GetDateTime(),
                Body = i.GetProperty("body").GetString() ?? ""
            });
        }

        return list;
    }
}