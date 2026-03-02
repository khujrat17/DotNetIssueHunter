using System.Text.Json;

namespace DotNetIssueHunter;

public static class RepoDiscovery
{
    public static async Task<List<string>> DiscoverDotNetRepos()
    {
        var url = "https://api.github.com/orgs/dotnet/repos?per_page=50";
        var json = await GitHubClient.RawGet(url);

        var doc = JsonDocument.Parse(json);
        var repos = new List<string>();

        foreach (var r in doc.RootElement.EnumerateArray())
        {
            if (r.GetProperty("archived").GetBoolean())
                continue;

            if (r.GetProperty("language").GetString() != "C#")
                continue;

            repos.Add($"dotnet/{r.GetProperty("name").GetString()}");
        }

        return repos;
    }
}