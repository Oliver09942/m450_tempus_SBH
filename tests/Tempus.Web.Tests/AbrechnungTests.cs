using System.Text.Json;
using Tempus.Core;

namespace Tempus.Web.Tests;

public class AbrechnungTests
{
    static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    static readonly int[] Vollzeit = [480, 480, 480, 480, 480, 0, 0];

    static StateSnapshot Report(Journal journal, int person, string month)
        => JsonSerializer.Deserialize<StateSnapshot>(
            JsonSerializer.Serialize(journal.State(person, month), JsonOptions), JsonOptions)!;

    static Journal JournalFor(TestDb db, int id, string name, string login, string role, string start, int opening = 0)
        => new(db.Connection, db.Actor(id, name, login, role, start, opening));

    [Fact]
    public void DatierterTeilzeitplan_WechseltAmStichtag_UndLiefertExakteSollzeit()
    {
        using var db = new TestDb();
        var person = db.AddPerson("Test Person", "test", "Mitarbeit", "2020-01-01");
        var project = db.AddProject();
        db.AddPlan(person, "2020-01-01", [480, 480, 0, 480, 0, 0, 0]);
        db.AddPlan(person, "2020-01-20", [240, 240, 240, 240, 0, 0, 0]);
        db.AddEntry(person, "2020-01-02", 8 * 60, 12 * 60, 0, project);
        db.AddEntry(person, "2020-01-06", 8 * 60, 17 * 60, 60, project);
        db.AddEntry(person, "2020-01-22", 9 * 60, 12 * 60 + 30, 30, project);
        db.AddEntry(person, "2020-01-27", 7 * 60, 11 * 60, 0, project);

        var report = Report(JournalFor(db, person, "Test Person", "test", "Mitarbeit", "2020-01-01"), person, "2020-01");

        Assert.Equal(5280, report.Summary.Planned);
        Assert.Equal(5280, report.Summary.Target);
        Assert.Equal(1140, report.Summary.Actual);
        Assert.Equal(0, report.Summary.Credit);
        Assert.Equal(0, report.Summary.Carry);
        Assert.Equal(-4140, report.Summary.Delta);
        Assert.Equal(-4140, report.Summary.Balance);
        Assert.Equal(0, report.Days.Single(d => d.Day == "2020-01-19").Plan);
        Assert.Equal(240, report.Days.Single(d => d.Day == "2020-01-20").Plan);
        Assert.Equal(0, report.Days.Single(d => d.Day == "2020-01-31").Plan);
    }

    [Fact]
    public void BewilligteAbwesenheiten_LiefernKorrekteGutschriftenUndZielReduktion()
    {
        using var db = new TestDb();
        var person = db.AddPerson("Test Person", "test", "Mitarbeit", "2020-02-01");
        var project = db.AddProject();
        db.AddPlan(person, "2020-02-01", Vollzeit);
        db.AddAbsence(person, "2020-02-03", "2020-02-04", "Ferien");
        db.AddAbsence(person, "2020-02-05", "2020-02-05", "Krankheit");
        db.AddAbsence(person, "2020-02-10", "2020-02-10", "Unbezahlter Urlaub");
        db.AddAbsence(person, "2020-02-11", "2020-02-11", "Sabbatical");
        db.AddAbsence(person, "2020-02-12", "2020-02-12", "Gleitzeitabbau");
        db.AddAbsence(person, "2020-02-13", "2020-02-13", "Ferien", "Beantragt");
        db.AddEntry(person, "2020-02-06", 8 * 60, 12 * 60, 0, project);

        var report = Report(JournalFor(db, person, "Test Person", "test", "Mitarbeit", "2020-02-01"), person, "2020-02");

        Assert.Equal(8640, report.Summary.Target);
        Assert.Equal(240, report.Summary.Actual);
        Assert.Equal(1440, report.Summary.Credit);
        Assert.Equal(-6960, report.Summary.Delta);
        Assert.Equal(-6960, report.Summary.Balance);

        var ferien = report.Days.Single(d => d.Day == "2020-02-03");
        Assert.Equal("Ferien", ferien.Kind);
        Assert.Equal(480, ferien.Soll);
        Assert.Equal(480, ferien.Gutschrift);
        Assert.Equal(0, ferien.Delta);

        var unbezahlt = report.Days.Single(d => d.Day == "2020-02-10");
        Assert.Equal("Unbezahlter Urlaub", unbezahlt.Kind);
        Assert.Equal(480, unbezahlt.Plan);
        Assert.Equal(0, unbezahlt.Soll);
        Assert.Equal(0, unbezahlt.Gutschrift);
        Assert.Equal(0, unbezahlt.Delta);

        var abbau = report.Days.Single(d => d.Day == "2020-02-12");
        Assert.Equal(480, abbau.Soll);
        Assert.Equal(0, abbau.Gutschrift);
        Assert.Equal(-480, abbau.Delta);

        var beantragt = report.Days.Single(d => d.Day == "2020-02-13");
        Assert.Null(beantragt.Kind);
        Assert.Equal(480, beantragt.Soll);
        Assert.Equal(0, beantragt.Gutschrift);
        Assert.Equal(-480, beantragt.Delta);
    }

    [Fact]
    public void Gleitzeitsaldo_WirdAusVormonatVorgetragen()
    {
        using var db = new TestDb();
        var person = db.AddPerson("Test Person", "test", "Mitarbeit", "2019-12-01", opening: 90);
        var project = db.AddProject();
        db.AddPlan(person, "2019-12-01", Vollzeit);
        for (var day = new DateOnly(2019, 12, 1); day <= new DateOnly(2019, 12, 31); day = day.AddDays(1))
        {
            if (Arbeitszeit.Wochentag(day) > 4) continue;
            db.AddEntry(person, day.Iso(), 8 * 60, (day.Day == 2 ? 17 : 16) * 60, 0, project);
        }
        db.AddEntry(person, "2020-01-02", 8 * 60, 16 * 60, 0, project);

        var report = Report(JournalFor(db, person, "Test Person", "test", "Mitarbeit", "2019-12-01", 90), person, "2020-01");

        Assert.Equal(150, report.Summary.Carry);
        Assert.Equal(11040, report.Summary.Target);
        Assert.Equal(480, report.Summary.Actual);
        Assert.Equal(0, report.Summary.Credit);
        Assert.Equal(-10560, report.Summary.Delta);
        Assert.Equal(-10410, report.Summary.Balance);
    }

    [Fact]
    public void Monatsabschluss_SperrtKorrekturen_UndWiederOeffnen_GibtFrei()
    {
        using var db = new TestDb();
        var person = db.AddPerson("Mia Muster", "mia", "Mitarbeit", "2020-03-01");
        var admin = db.AddPerson("Ada Admin", "admin", "Administration", "2020-01-01");
        var project = db.AddProject();
        db.AddPlan(person, "2020-03-01", Vollzeit);
        var adminJournal = JournalFor(db, admin, "Ada Admin", "admin", "Administration", "2020-01-01");
        var personJournal = JournalFor(db, person, "Mia Muster", "mia", "Mitarbeit", "2020-03-01");

        adminJournal.Close(person, new Abschluss("2020-03", true));
        Assert.True(Report(personJournal, person, "2020-03").Closed);
        Assert.Throws<Fachfehler>(() => personJournal.Save(0, new Buchung("2020-03-10", "08:00", "12:00", 0, project, "")));

        adminJournal.Close(person, new Abschluss("2020-03", false));
        Assert.False(Report(personJournal, person, "2020-03").Closed);
        personJournal.Save(0, new Buchung("2020-03-10", "08:00", "12:00", 0, project, ""));

        var report = Report(personJournal, person, "2020-03");
        Assert.Equal(240, report.Summary.Actual);
        Assert.Equal("2020-03-10", report.Entries.Single().Day);
    }

    [Fact]
    public void Monatsabschluss_ErzwingtChronologischeReihenfolge()
    {
        using var db = new TestDb();
        var person = db.AddPerson("Mia Muster", "mia", "Mitarbeit", "2020-01-01");
        var admin = db.AddPerson("Ada Admin", "admin", "Administration", "2020-01-01");
        var adminJournal = JournalFor(db, admin, "Ada Admin", "admin", "Administration", "2020-01-01");

        Assert.Throws<Fachfehler>(() => adminJournal.Close(person, new Abschluss("2020-03", true)));
        adminJournal.Close(person, new Abschluss("2020-01", true));
        adminJournal.Close(person, new Abschluss("2020-02", true));
        adminJournal.Close(person, new Abschluss("2020-03", true));
    }

    [Fact]
    public void Lohnblatt_BerechnetCHFBruttoNetto_UndAktualisiertNachKorrektur()
    {
        using var db = new TestDb();
        var person = db.AddPerson("Lara Lohn", "lara", "Mitarbeit", "2020-05-01");
        var hr = db.AddPerson("Hanna HR", "hr", "HR", "2020-01-01");
        var project = db.AddProject();
        db.AddPlan(person, "2020-05-01", Vollzeit);
        db.AddEntry(person, "2020-05-04", 8 * 60, 16 * 60, 0, project);
        db.AddEntry(person, "2020-05-05", 8 * 60, 16 * 60, 0, project);
        db.AddEntry(person, "2020-05-06", 8 * 60, 16 * 60, 0, project);
        db.AddAbsence(person, "2020-05-07", "2020-05-08", "Ferien");
        var hrJournal = JournalFor(db, hr, "Hanna HR", "hr", "HR", "2020-01-01");
        var eingabe = new LohnEingabe("Muster AG", "Stundenlohn", 30m, 100m, 50m, 60m, 40m, 20m, 100m, 10m, "", false);

        hrJournal.SaveSlip(person, "2020-05", eingabe);
        var erstes = hrJournal.ReadSlip(person, "2020-05")!;

        Assert.Equal(new LohnBetrag(2400, 1200.00m, 1350.00m, 230.00m, 1120.00m), erstes.Betrag);

        db.AddEntry(person, "2020-05-11", 8 * 60, 12 * 60, 0, project);
        hrJournal.SaveSlip(person, "2020-05", eingabe);
        var korrigiert = hrJournal.ReadSlip(person, "2020-05")!;

        Assert.Equal(new LohnBetrag(2640, 1320.00m, 1470.00m, 230.00m, 1240.00m), korrigiert.Betrag);
    }

    [Fact]
    public void DefinitivesLohnblatt_ErfordertAbgeschlossenenMonat_UndLaesstSichWiederOeffnen()
    {
        using var db = new TestDb();
        var person = db.AddPerson("Lara Lohn", "lara", "Mitarbeit", "2020-06-01");
        var hr = db.AddPerson("Hanna HR", "hr", "HR", "2020-01-01");
        var admin = db.AddPerson("Ada Admin", "admin", "Administration", "2020-01-01");
        db.AddPlan(person, "2020-06-01", Vollzeit);
        var hrJournal = JournalFor(db, hr, "Hanna HR", "hr", "HR", "2020-01-01");
        var adminJournal = JournalFor(db, admin, "Ada Admin", "admin", "Administration", "2020-01-01");
        var definitiv = new LohnEingabe("Muster AG", "Monatslohn", 6000m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, "", true);

        Assert.Throws<Fachfehler>(() => hrJournal.SaveSlip(person, "2020-06", definitiv));

        adminJournal.Close(person, new Abschluss("2020-06", true));
        hrJournal.SaveSlip(person, "2020-06", definitiv);
        Assert.True(hrJournal.ReadSlip(person, "2020-06")!.Eingabe.Definitiv);
        Assert.Throws<Fachfehler>(() => hrJournal.SaveSlip(person, "2020-06", definitiv with { Definitiv = false }));

        hrJournal.ReopenSlip(person, "2020-06");
        Assert.False(hrJournal.ReadSlip(person, "2020-06")!.Eingabe.Definitiv);
        hrJournal.SaveSlip(person, "2020-06", definitiv with { Definitiv = false, Ansatz = 6500m });

        Assert.Equal(6500.00m, hrJournal.ReadSlip(person, "2020-06")!.Betrag.Netto);
    }

    sealed class StateSnapshot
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
