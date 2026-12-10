using System.Text.RegularExpressions;

namespace Tempus.Web.Tests.Perf;

/// <summary>Parses detailts.txt (entrance credentials, shared password, account table).</summary>
public sealed record TestDetails(
    string BaseUrl,
    string EntranceUser,
    string EntrancePassword,
    string AppPassword,
    IReadOnlyList<(string Login, string Role)> Accounts)
{
    public static TestDetails Load()
    {
        var text = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "detailts.txt"));

        var url = Regex.Match(text, @"https://\S+?(?=\.(\s|$))").Value;
        var entrance = Regex.Match(text, @"username\s+`([^`]+)`\s+and password\s+`([^`]+)`");
        var appPassword = Regex.Match(text, @"application accounts start with password\s+`([^`]+)`");
        var accounts = Regex.Matches(text, @"^\|[^|]+\|\s*`([^`]+)`\s*\|\s*([^|]+?)\s*\|", RegexOptions.Multiline)
            .Select(m => (m.Groups[1].Value, m.Groups[2].Value))
            .ToList();

        if (url.Length == 0 || !entrance.Success || !appPassword.Success || accounts.Count == 0)
            throw new InvalidOperationException("detailts.txt could not be parsed.");

        return new TestDetails(url, entrance.Groups[1].Value, entrance.Groups[2].Value,
            appPassword.Groups[1].Value, accounts);
    }
}
