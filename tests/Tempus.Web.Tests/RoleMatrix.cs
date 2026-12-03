namespace Tempus.Web.Tests;

/// <summary>Roles as stored in people.role: Mitarbeit, Projektleitung, Entwicklungsleitung, HR, Administration.</summary>
public enum Role { Employee, ProjectLead, DevelopmentLead, Hr, Administration }

/// <summary>Demo account (password for all: <see cref="RoleMatrix.Password"/>).</summary>
public record Account(string Login, Role Role);

/// <summary>Who may call an endpoint? Own and foreign data are evaluated separately.</summary>
public record Endpoint(string Name, string Method, string Path, Role[] Own, Role[] Foreign, string Source, string Note = "")
{
    public bool IsAllowed(Role role, bool foreign) => (foreign ? Foreign : Own).Contains(role);
    public override string ToString() => $"{Method} {Path}";
}

/// <summary>
/// R1 role matrix. Single source of truth for the role-permission tests.
/// "Own" = data of the logged-in person, "Foreign" = data of other people / other leads' projects.
/// Rejected = HTTP 401 (no session), 403 (Zugriff) or 400 (business error, e.g. "Buchung nicht gefunden").
/// </summary>
public static class RoleMatrix
{
    public const string Password = "Tempus-Demo26!";

    // --- Accounts -------------------------------------------------------------------------------------------------
    public static readonly Account[] Accounts =
    [
        new("nora", Role.Employee),
        new("samira", Role.ProjectLead),          // project: Kundenportal
        new("mara", Role.ProjectLead),            // projects: Betrieb & Support, Interne Weiterbildung
        new("jonas", Role.DevelopmentLead),
        new("hr", Role.Hr),
        new("admin", Role.Administration),
        .. Enumerable.Range(1, 43).Select(i => new Account($"team{i:00}", Role.Employee)),
    ];

    /// <summary>One representative per role, used for the endpoint cross product.</summary>
    public static readonly Account[] Representatives = Accounts.GroupBy(a => a.Role).Select(g => g.First()).ToArray();

    // --- Project leads --------------------------------------------------------------------------------------------
    public static readonly Dictionary<string, string[]> LedProjects = new()
    {
        ["samira"] = ["Kundenportal"],
        ["mara"] = ["Betrieb & Support", "Interne Weiterbildung"],
    };

    // --- Endpoints ------------------------------------------------------------------------------------------------
    static readonly Role[] All = Enum.GetValues<Role>();
    static readonly Role[] Nobody = [];
    static readonly Role[] Personnel = [Role.Hr, Role.Administration];
    static readonly Role[] AdminOnly = [Role.Administration];

    public static readonly Endpoint[] Endpoints =
    [
        // Own data
        new("State",            "GET",    "/api/state",                    All, Personnel, "Journal.Owner: foreign ?person only for HR/Administration"),
        new("Create entry",     "POST",   "/api/entries",                  All, Nobody, "Journal.Save: always actor.Id"),
        new("Update entry",     "PUT",    "/api/entries/{id}",             All, Nobody, "Journal.Existing: own only (otherwise 400 'not found')", "Even HR/Admin cannot change foreign entries"),
        new("Delete entry",     "DELETE", "/api/entries/{id}",             All, Nobody, "Journal.Existing"),
        new("Start timer",      "POST",   "/api/timer/start",              All, Nobody, "Journal.Start"),
        new("Stop timer",       "POST",   "/api/timer/stop",               All, Nobody, "Journal.Stop"),
        new("Cancel timer",     "DELETE", "/api/timer",                    All, Nobody, "Journal.CancelTimer"),
        new("Request absence",  "POST",   "/api/absences",                 All, Nobody, "Journal.Request"),
        new("Change password",  "POST",   "/api/password",                 All, Nobody, "Journal.ChangePassword"),

        // Absences
        new("Decide absence",   "PUT",    "/api/absences/{id}",            All, Personnel, "Journal.Decide -> Manages(): HR/Administration only",
            "Own: only status 'Zurückgezogen'. HR not for self. Project/development leads must NOT decide and must not see absence reasons of others"),

        // Time closing
        new("Close month",      "POST",   "/api/people/{id}/close",        AdminOnly, Personnel, "Journal.Close -> Manages()", "Own month: Administration only (HR may not close its own month)"),

        // Project view
        new("Project report",   "GET",    "/api/project-report",           [Role.ProjectLead, Role.DevelopmentLead, Role.Administration], Nobody, "Projektbericht.cs",
            "ProjectLead: own projects only (see LedProjects); DevelopmentLead/Administration: all"),

        // HR / payroll
        new("Hours report",     "GET",    "/api/hr/hours",                 Personnel, Personnel, "Personalbuero.Hr()"),
        new("Read slip",        "GET",    "/api/hr/slip/{id}",             Personnel, Personnel, "Personalbuero.Hr()"),
        new("Save slip",        "PUT",    "/api/hr/slip/{id}",             Personnel, Personnel, "Personalbuero.Hr()"),
        new("Reopen slip",      "POST",   "/api/hr/slip/{id}/reopen",      Personnel, Personnel, "Personalbuero.ReopenSlip -> Hr()"),

        // Administration
        new("Create person",    "POST",   "/api/people",                   AdminOnly, AdminOnly, "Journal.Admin()"),
        new("Change schedule",  "POST",   "/api/people/{id}/plan",         AdminOnly, AdminOnly, "Journal.Schedule -> Admin()"),
        new("Create project",   "POST",   "/api/projects",                 AdminOnly, AdminOnly, "Journal.AddProject -> Admin()"),
        new("Set project lead", "PUT",    "/api/projects/{id}/lead",       AdminOnly, AdminOnly, "Projektbericht.SetLead -> Admin()"),
    ];

    // --- xUnit data -----------------------------------------------------------------------------------------------
    /// <summary>(login, role) for all 49 demo accounts.</summary>
    public static TheoryData<string, Role> AccountData()
    {
        var d = new TheoryData<string, Role>();
        foreach (var a in Accounts) d.Add(a.Login, a.Role);
        return d;
    }

    /// <summary>(endpoint, login, foreign, expected allowed) for endpoint x role representative x own/foreign.</summary>
    public static TheoryData<Endpoint, string, bool, bool> CrossProduct()
    {
        var d = new TheoryData<Endpoint, string, bool, bool>();
        foreach (var e in Endpoints)
            foreach (var a in Representatives)
                foreach (var foreign in new[] { false, true })
                    d.Add(e, a.Login, foreign, e.IsAllowed(a.Role, foreign));
        return d;
    }

    /// <summary>Without a session every endpoint returns 401.</summary>
    public static TheoryData<Endpoint> Anonymous()
    {
        var d = new TheoryData<Endpoint>();
        foreach (var e in Endpoints) d.Add(e);
        return d;
    }
}
