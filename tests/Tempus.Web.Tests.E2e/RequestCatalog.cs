using System.Text.Json;
using Dapper;
using Microsoft.Data.Sqlite;
using Tempus.Core;

namespace Tempus.Web.Tests.E2e;

/// <summary>Concrete data for building requests: ids of the acting person and of a foreign person.</summary>
public record Context(int ActorId, int OtherId, int ActorEntryId, int OtherEntryId, int ActorAbsenceId, int OtherAbsenceId)
{
    public static string Month => Today.AddMonths(-1).ToString("yyyy-MM");
    public static string OldMonth => Today.AddMonths(-2).ToString("yyyy-MM");
    public static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);
    public static DateOnly FirstOfLastMonth => new DateOnly(Today.Year, Today.Month, 1).AddMonths(-1);

    /// <summary>Placeholder ids for requests that are rejected before reaching any handler (no session).</summary>
    public static Context Dummy => new(1, 2, 1, 2, 1, 2);

    public static Context Load(SqliteConnection db, string login)
    {
        var actor = db.ExecuteScalar<int>("select id from people where login=@login", new { login });
        var other = db.ExecuteScalar<int>("select id from people where login=@login", new { login = login == "nora" ? "luca" : "nora" });
        int Entry(int owner) => db.ExecuteScalar<int>("select coalesce(min(id),0) from entries where owner=@owner", new { owner });
        int Absence(int owner) => db.ExecuteScalar<int>("select coalesce(min(id),0) from absences where owner=@owner", new { owner });
        return new(actor, other, Entry(actor), Entry(other), Absence(actor), Absence(other));
    }
}

/// <summary>Builds a valid request per endpoint and prepares the database state it needs.</summary>
public static class RequestCatalog
{
    static readonly int[] FullWeek = [480, 480, 480, 480, 480, 0, 0];

    /// <summary>State that must exist before the request can succeed for an authorized caller.</summary>
    public static void Arrange(Endpoint endpoint, SqliteConnection db)
    {
        switch (endpoint.ToString())
        {
            case "PUT /api/absences/{id}": // one open request per person, far in the future
                db.Execute("insert into absences(owner,von,bis,kind,note,status) select id,@von,@bis,'Ferien','','Beantragt' from people",
                    new { von = Context.Today.AddDays(40).ToString("yyyy-MM-dd"), bis = Context.Today.AddDays(41).ToString("yyyy-MM-dd") });
                break;
            case "POST /api/timer/stop":
            case "DELETE /api/timer": // running timer since midnight for everybody
                db.Execute("insert into timers select id,@day,0,1,'' from people", new { day = Context.Today.ToString("yyyy-MM-dd") });
                break;
            case "POST /api/hr/slip/{id}/reopen": // definitive slips two months back
                foreach (var p in db.Query<(int Id, string Name, string Login)>("select id,name,login from people"))
                {
                    var input = Slip(true);
                    var slip = new Lohnblatt(p.Name, p.Login, Context.OldMonth, "seed", "2000-01-01 00:00 +00:00", input, Lohn.Berechne(input, 0));
                    db.Execute("insert into payroll values(@id,@month,1,@json)", new { id = p.Id, month = Context.OldMonth, json = JsonSerializer.Serialize(slip) });
                }
                break;
        }
    }

    static LohnEingabe Slip(bool final) => new("ACME AG", "Stundenlohn", 30m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, "", final);

    /// <summary>
    /// Request for an authorized-style call. <paramref name="foreign"/> targets another person's data.
    /// Returns null when the endpoint has no meaningful foreign variant (the API only ever acts on the caller).
    /// </summary>
    public static HttpRequestMessage? Build(Endpoint endpoint, bool foreign, Context c)
    {
        var target = foreign ? c.OtherId : c.ActorId;
        var m = Context.Month;
        var day = Context.FirstOfLastMonth.ToString("yyyy-MM-dd");
        var entry = new { day, from = "20:00", to = "21:00", pause = 0, projectId = 1, note = "e2e" };
        var request = endpoint.ToString() switch
        {
            "GET /api/state" => Get($"/api/state?person={target}&month={m}"),
            "POST /api/entries" => foreign ? null : Json(HttpMethod.Post, "/api/entries", entry),
            "PUT /api/entries/{id}" => Json(HttpMethod.Put, $"/api/entries/{(foreign ? c.OtherEntryId : c.ActorEntryId)}", entry),
            "DELETE /api/entries/{id}" => new HttpRequestMessage(HttpMethod.Delete, $"/api/entries/{(foreign ? c.OtherEntryId : c.ActorEntryId)}"),
            "POST /api/timer/start" => foreign ? null : Json(HttpMethod.Post, "/api/timer/start", new { projectId = 1, note = "" }),
            "POST /api/timer/stop" => foreign ? null : Json(HttpMethod.Post, "/api/timer/stop", new { pause = 0 }),
            "DELETE /api/timer" => foreign ? null : new HttpRequestMessage(HttpMethod.Delete, "/api/timer"),
            "POST /api/absences" => foreign ? null : Json(HttpMethod.Post, "/api/absences",
                new { von = Context.Today.AddDays(10).ToString("yyyy-MM-dd"), bis = Context.Today.AddDays(11).ToString("yyyy-MM-dd"), kind = "Ferien", note = "" }),
            "POST /api/password" => foreign ? null : Json(HttpMethod.Post, "/api/password", new { old = RoleMatrix.Password, newPassword = "Tempus-Neu26!x" }),
            // Own: withdraw the own request. Foreign: approve somebody else's request.
            "PUT /api/absences/{id}" => Json(HttpMethod.Put, $"/api/absences/{(foreign ? c.OtherAbsenceId : c.ActorAbsenceId)}",
                new { status = foreign ? "Bewilligt" : "Zurückgezogen" }),
            "POST /api/people/{id}/close" => Json(HttpMethod.Post, $"/api/people/{target}/close", new { month = m, closed = true }),
            "GET /api/project-report" => foreign ? null : Get($"/api/project-report?month={m}"),
            "GET /api/hr/hours" => Get($"/api/hr/hours?month={m}"),
            "GET /api/hr/slip/{id}" => Get($"/api/hr/slip/{target}?month={m}"),
            "PUT /api/hr/slip/{id}" => Json(HttpMethod.Put, $"/api/hr/slip/{target}?month={m}", Slip(false)),
            "POST /api/hr/slip/{id}/reopen" => new HttpRequestMessage(HttpMethod.Post, $"/api/hr/slip/{target}/reopen?month={Context.OldMonth}"),
            "POST /api/people" => Json(HttpMethod.Post, "/api/people", new
            {
                name = "Test Person", login = "e2e.person", password = "Tempus-Test26!x", role = "Mitarbeit",
                start = Context.Today.ToString("yyyy-MM-dd"), opening = 0, minutes = FullWeek,
            }),
            "POST /api/people/{id}/plan" => Json(HttpMethod.Post, $"/api/people/{target}/plan", new { since = Context.Today.ToString("yyyy-MM-dd"), minutes = FullWeek }),
            "POST /api/projects" => Json(HttpMethod.Post, "/api/projects", new { name = "E2E Projekt" }),
            "PUT /api/projects/{id}/lead" => Json(HttpMethod.Put, "/api/projects/1/lead", new { personId = 3 }),
            var other => throw new NotSupportedException($"No request defined for {other}"),
        };
        return request;
    }

    static HttpRequestMessage Get(string url) => new(HttpMethod.Get, url);
    static HttpRequestMessage Json(HttpMethod method, string url, object body) => new(method, url) { Content = JsonContent.Create(body) };
}
