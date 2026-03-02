using System.Text.Json;
using System.Text;

namespace DotNetIssueHunter;

public static class ExportService
{
    public static void ToJson(IEnumerable<IssueResult> issues)
    {
        var json = JsonSerializer.Serialize(issues,
            new JsonSerializerOptions { WriteIndented = true });

        File.WriteAllText("issues.json", json);
    }

    public static void ToCsv(IEnumerable<IssueResult> issues)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Repo,Title,Score,Url");

        foreach (var i in issues)
            sb.AppendLine($"{i.Repo},\"{i.Title}\",{i.Score},{i.Url}");

        File.WriteAllText("issues.csv", sb.ToString());
    }
}