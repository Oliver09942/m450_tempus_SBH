using System.Text.Json;
using Dapper;
using Tempus.Web;

namespace Tempus.Web.Tests;

internal static class TestHelpers
{
    internal static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    internal static StateSnapshot Report(Journal journal, int person, string month)
        => JsonSerializer.Deserialize<StateSnapshot>(
            JsonSerializer.Serialize(journal.State(person, month), JsonOptions), JsonOptions)!;

    internal static Journal JournalFor(TestDb db, int id, string name, string login, string role, string start, int opening = 0)
        => new(db.Connection, db.Actor(id, name, login, role, start, opening));

    internal static string Snapshot(TestDb db, Journal journal, int person, string month)
    {
        var s = Report(journal, person, month);
        return JsonSerializer.Serialize(new
        {
            s.Summary,
            s.Days,
            s.Entries,
            s.Absences,
            s.Plans,
            Closings = db.Connection.ExecuteScalar<int>("select count(*) from closings where owner=@owner", new { owner = person }),
            Payroll = db.Connection.ExecuteScalar<int>("select count(*) from payroll where owner=@owner", new { owner = person }),
            Timers = db.Connection.ExecuteScalar<int>("select count(*) from timers where owner=@owner", new { owner = person }),
            People = db.Connection.ExecuteScalar<int>("select count(*) from people"),
            Projects = db.Connection.ExecuteScalar<int>("select count(*) from projects")
        }, JsonOptions);
    }

    internal sealed class StateSnapshot
    {
        public Person Person { get; set; } = null!;
        public Plan[] Plans { get; set; } = [];
        public Zeit[] Entries { get; set; } = [];
        public Absenz[] Absences { get; set; } = [];
        public List<Tageszeile> Days { get; set; } = [];
        public Summe Summary { get; set; } = null!;
        public bool Closed { get; set; }
    }
}
