using Dapper;
using Microsoft.Data.Sqlite;
using Tempus.Web;

namespace Tempus.Web.Tests;

internal sealed class TestDb : IDisposable
{
    public SqliteConnection Connection { get; }

    public TestDb()
    {
        Connection = new SqliteConnection("Data Source=:memory:");
        Connection.Open();
        Connection.Execute("""
            CREATE TABLE people(id INTEGER PRIMARY KEY, name TEXT NOT NULL, login TEXT UNIQUE COLLATE NOCASE NOT NULL,
                role TEXT NOT NULL, start TEXT NOT NULL, opening INTEGER NOT NULL, hash TEXT NOT NULL,
                version INTEGER NOT NULL DEFAULT 1);
            CREATE TABLE plans(owner INTEGER NOT NULL, since TEXT NOT NULL, minutes TEXT NOT NULL, PRIMARY KEY(owner, since));
            CREATE TABLE projects(id INTEGER PRIMARY KEY, name TEXT UNIQUE COLLATE NOCASE NOT NULL);
            CREATE TABLE entries(id INTEGER PRIMARY KEY, owner INTEGER NOT NULL, day TEXT NOT NULL, fromMin INTEGER NOT NULL,
                toMin INTEGER NOT NULL, pause INTEGER NOT NULL, projectId INTEGER NOT NULL, note TEXT NOT NULL);
            CREATE TABLE project_leads(project INTEGER PRIMARY KEY, person INTEGER NOT NULL);
            CREATE TABLE absences(id INTEGER PRIMARY KEY, owner INTEGER NOT NULL, von TEXT NOT NULL, bis TEXT NOT NULL,
                kind TEXT NOT NULL, status TEXT NOT NULL, note TEXT NOT NULL);
            CREATE TABLE closings(owner INTEGER NOT NULL, month TEXT NOT NULL, PRIMARY KEY(owner, month));
            CREATE TABLE timers(owner INTEGER PRIMARY KEY, day TEXT NOT NULL, fromMin INTEGER NOT NULL, projectId INTEGER NOT NULL, note TEXT NOT NULL);
            CREATE TABLE payroll(owner INTEGER NOT NULL, month TEXT NOT NULL, final INTEGER NOT NULL, payload TEXT NOT NULL,
                PRIMARY KEY(owner, month));
            CREATE TABLE audit(id INTEGER PRIMARY KEY, at TEXT NOT NULL, actor INTEGER NOT NULL, owner INTEGER NOT NULL, action TEXT NOT NULL);
            """);
    }

    public int AddPerson(string name, string login, string role, string start, int opening = 0)
    {
        Connection.Execute("insert into people(name, login, role, start, opening, hash) values(@name, @login, @role, @start, @opening, 'x')",
            new { name, login, role, start, opening });
        return Connection.ExecuteScalar<int>("select last_insert_rowid()");
    }

    public int AddProject(string name = "Testprojekt")
    {
        Connection.Execute("insert into projects(name) values(@name)", new { name });
        return Connection.ExecuteScalar<int>("select last_insert_rowid()");
    }

    public void AddPlan(int owner, string since, int[] dayMinutes)
    {
        Connection.Execute("insert into plans values(@owner, @since, @minutes)",
            new { owner, since, minutes = string.Join(',', dayMinutes) });
    }

    public void AddEntry(int owner, string day, int from, int to, int pause, int project, string note = "")
    {
        Connection.Execute("insert into entries(owner, day, fromMin, toMin, pause, projectId, note) values(@owner, @day, @from, @to, @pause, @project, @note)",
            new { owner, day, from, to, pause, project, note });
    }

    public void AddAbsence(int owner, string von, string bis, string kind, string status = "Bewilligt")
    {
        Connection.Execute("insert into absences(owner, von, bis, kind, status, note) values(@owner, @von, @bis, @kind, @status, '')",
            new { owner, von, bis, kind, status });
    }

    public void AddTimer(int owner, string day, int from, int project, string note = "")
    {
        Connection.Execute("insert into timers values(@owner, @day, @from, @project, @note)",
            new { owner, day, from, project, note });
    }

    public Person Actor(int id, string name, string login, string role, string start, int opening = 0)
        => new() { Id = id, Name = name, Login = login, Role = role, Start = start, Opening = opening };

    public void Dispose() => Connection.Dispose();
}
