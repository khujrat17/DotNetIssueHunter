
namespace DotNetIssueHunter
{

    public class Program
    {
        public static async Task Main()
        {


            Console.WriteLine("🔍 Hunting real .NET issues...\n");

            // 1️⃣ Discover real .NET repos automatically
            var discoveredRepos = await RepoDiscovery.DiscoverDotNetRepos();
            Console.WriteLine($"🔍 Found {discoveredRepos.Count} .NET repos\n");

            // 2️⃣ Collect results
            var results = new List<IssueResult>();

            foreach (var repo in discoveredRepos)
            {
                Console.WriteLine($"➡ Scanning {repo}...");

                var issues = await GitHubClient.GetIssues(repo);

                foreach (var issue in issues)
                {
                    var score = IssueScorer.Score(issue);

                    if (score <= 30)
                    {
                        results.Add(new IssueResult(
                            repo,
                            issue.Title,
                            score,
                            issue.Url
                        ));

                        Console.WriteLine($"✔ {issue.Title}");
                        Console.WriteLine($"Score: {score}");
                        Console.WriteLine(issue.Url + "\n");
                    }
                }
            }

            // 3️⃣ Export once (important)
            ExportService.ToJson(results);
            ExportService.ToCsv(results);

            Console.WriteLine("📦 Exported issues.json & issues.csv");
            Console.WriteLine($"✅ Total easy issues found: {results.Count}");

        }
    }
}