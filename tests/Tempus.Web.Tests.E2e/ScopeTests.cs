using System.Net;
using System.Text.Json;

namespace Tempus.Web.Tests.E2e;

/// <summary>R1 data scope: who sees which people and projects. Read-only, shares one app instance.</summary>
public class ScopeTests(ReadOnlyTempusFactory factory) : IClassFixture<ReadOnlyTempusFactory>
{
    static string Month => Context.Month;

    static async Task<JsonElement> Json(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
    }

    public static TheoryData<string, Role> AllAccounts() => RoleMatrix.AccountData();

    [Theory]
    [MemberData(nameof(AllAccounts))]
    public async Task Foreign_state_is_only_readable_by_HR_and_Administration(string login, Role role)
    {
        var client = await factory.LoginAsync(login);
        var foreignLogin = login == "nora" ? "luca" : "nora";
        var response = await client.GetAsync($"/api/state?person={factory.PersonId(foreignLogin)}&month={Month}");
        Assert.Equal(role is Role.Hr or Role.Administration ? HttpStatusCode.OK : HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(AllAccounts))]
    public async Task Own_state_is_always_readable_and_lists_only_oneself_without_personnel_rights(string login, Role role)
    {
        var client = await factory.LoginAsync(login);
        var state = await Json(await client.GetAsync($"/api/state?month={Month}"));
        Assert.Equal(login, state.GetProperty("person").GetProperty("login").GetString());
        var people = state.GetProperty("people").GetArrayLength();
        Assert.Equal(role is Role.Hr or Role.Administration ? 50 : 1, people);
    }

    [Theory]
    [InlineData("samira", new[] { "Kundenportal" })]
    [InlineData("mara", new[] { "Betrieb & Support", "Interne Weiterbildung" })]
    [InlineData("jonas", new[] { "Betrieb & Support", "Interne Weiterbildung", "Kundenportal" })]
    [InlineData("admin", new[] { "Betrieb & Support", "Interne Weiterbildung", "Kundenportal" })]
    public async Task Project_report_contains_exactly_the_visible_projects(string login, string[] expected)
    {
        var client = await factory.LoginAsync(login);
        var report = await Json(await client.GetAsync($"/api/project-report?month={Month}"));
        var names = report.GetProperty("projekte").EnumerateArray().Select(p => p.GetProperty("name").GetString()!).Order().ToArray();
        Assert.Equal(expected.Order().ToArray(), names);
    }

    [Fact]
    public async Task Project_leads_cannot_see_each_others_projects_in_the_report()
    {
        foreach (var (login, led) in RoleMatrix.LedProjects)
        {
            var client = await factory.LoginAsync(login);
            var report = await Json(await client.GetAsync($"/api/project-report?month={Month}"));
            var names = report.GetProperty("projekte").EnumerateArray().Select(p => p.GetProperty("name").GetString()!);
            Assert.All(names, n => Assert.Contains(n, led));
        }
    }

    [Theory]
    [InlineData("samira")]
    [InlineData("mara")]
    [InlineData("jonas")]
    public async Task Leads_cannot_read_payroll_or_hours_of_anybody(string login)
    {
        var client = await factory.LoginAsync(login);
        foreach (var target in new[] { "nora", login })
        {
            var id = factory.PersonId(target);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync($"/api/hr/slip/{id}?month={Month}")).StatusCode);
        }
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync($"/api/hr/hours?month={Month}")).StatusCode);
    }

    [Fact]
    public async Task HR_has_full_access_to_hours_and_slips()
    {
        var client = await factory.LoginAsync("hr");
        var hours = await Json(await client.GetAsync($"/api/hr/hours?month={Month}"));
        Assert.Equal(50, hours.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"/api/hr/slip/{factory.PersonId("nora")}?month={Month}")).StatusCode);
    }

    [Fact]
    public async Task Wrong_password_and_unknown_login_return_401()
    {
        var anonymous = factory.CreateAnonymousClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.PostAsJsonAsync("/api/login", new { login = "nora", password = "wrong-password" })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.PostAsJsonAsync("/api/login", new { login = "nobody", password = RoleMatrix.Password })).StatusCode);
    }

    [Fact]
    public async Task Session_is_invalid_after_logout()
    {
        var client = await factory.LoginAsync("luca");
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/state")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsync("/api/logout", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/state")).StatusCode);
    }
}
