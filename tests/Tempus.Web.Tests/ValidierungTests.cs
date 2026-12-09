using System.Globalization;
using Dapper;
using Tempus.Core;
using Tempus.Web;

namespace Tempus.Web.Tests;

public class ValidierungTests
{
    static readonly int[] Vollzeit = [480, 480, 480, 480, 480, 0, 0];

    static Journal JournalFor(TestDb db, int id, string name, string login, string role, string start, int opening = 0)
        => TestHelpers.JournalFor(db, id, name, login, role, start, opening);

    static TestHelpers.StateSnapshot Report(Journal journal, int person, string month) => TestHelpers.Report(journal, person, month);

    static string Snapshot(TestDb db, Journal journal, int person, string month) => TestHelpers.Snapshot(db, journal, person, month);

    static string Meldung(Action aktion) => Assert.Throws<Fachfehler>(aktion).Message;

    [Fact]
    public void UeberlappendeBuchung_WirdAbgewiesen_UndBestehendeBuchungBleibtUnveraendert()
    {
        using var db = new TestDb();
        var person = db.AddPerson("Test Person", "test", "Mitarbeit", "2020-07-01");
        var project = db.AddProject();
        db.AddPlan(person, "2020-07-01", Vollzeit);
        var journal = JournalFor(db, person, "Test Person", "test", "Mitarbeit", "2020-07-01");
        journal.Save(0, new Buchung("2020-07-06", "08:00", "12:00", 0, project, ""));
        var vorher = Snapshot(db, journal, person, "2020-07");

        Assert.Equal("Dieser Zeitraum überschneidet sich mit einer Buchung.",
            Meldung(() => journal.Save(0, new Buchung("2020-07-06", "11:00", "15:00", 0, project, ""))));

        Assert.Equal(vorher, Snapshot(db, journal, person, "2020-07"));
        var eintrag = Assert.Single(Report(journal, person, "2020-07").Entries);
        Assert.Equal("08:00", $"{eintrag.FromMin / 60:00}:{eintrag.FromMin % 60:00}");
        Assert.Equal("12:00", $"{eintrag.ToMin / 60:00}:{eintrag.ToMin % 60:00}");
    }

    [Fact]
    public void UnplausiblePause_UndUngueltigeZeitformate_WerdenAbgewiesen()
    {
        using var db = new TestDb();
        var person = db.AddPerson("Test Person", "test", "Mitarbeit", "2020-07-01");
        var project = db.AddProject();
        db.AddPlan(person, "2020-07-01", Vollzeit);
        var journal = JournalFor(db, person, "Test Person", "test", "Mitarbeit", "2020-07-01");
        var vorher = Snapshot(db, journal, person, "2020-07");

        Assert.Equal("Die Pause muss kürzer als die erfasste Zeit sein.",
            Meldung(() => journal.Save(0, new Buchung("2020-07-06", "08:00", "12:00", 240, project, ""))));
        Assert.Equal("Die Pause muss kürzer als die erfasste Zeit sein.",
            Meldung(() => journal.Save(0, new Buchung("2020-07-06", "08:00", "12:00", -1, project, ""))));
        Assert.Equal("Zeit bitte als HH:mm eingeben.",
            Meldung(() => journal.Save(0, new Buchung("2020-07-06", "08:60", "12:00", 0, project, ""))));
        Assert.Equal("Bitte ein gültiges Datum zwischen 2000 und 2099 wählen.",
            Meldung(() => journal.Save(0, new Buchung("06.07.2020", "08:00", "12:00", 0, project, ""))));

        Assert.Equal(vorher, Snapshot(db, journal, person, "2020-07"));
    }

    [Fact]
    public void EndeGleichBeginn_UndEndeInDerZukunft_WerdenAbgewiesen()
    {
        var heute = DateOnly.FromDateTime(DateTime.Now);
        using var db = new TestDb();
        var person = db.AddPerson("Test Person", "test", "Mitarbeit", heute.AddDays(-7).Iso());
        var project = db.AddProject();
        db.AddPlan(person, heute.AddDays(-7).Iso(), Vollzeit);
        var journal = JournalFor(db, person, "Test Person", "test", "Mitarbeit", heute.AddDays(-7).Iso());
        var monat = heute.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        var vorher = Snapshot(db, journal, person, monat);

        Assert.Equal("Das Ende muss am selben Tag nach dem Beginn liegen.",
            Meldung(() => journal.Save(0, new Buchung(heute.Iso(), "08:00", "08:00", 0, project, ""))));
        Assert.Equal("Das Ende liegt in der Zukunft.",
            Meldung(() => journal.Save(0, new Buchung(heute.Iso(), "08:00", "24:00", 0, project, ""))));
        Assert.Equal("Arbeitstag liegt ausserhalb des zulässigen Zeitraums.",
            Meldung(() => journal.Save(0, new Buchung(heute.AddDays(1).Iso(), "08:00", "12:00", 0, project, ""))));
        Assert.Equal("Arbeitstag liegt ausserhalb des zulässigen Zeitraums.",
            Meldung(() => journal.Save(0, new Buchung(heute.AddDays(-8).Iso(), "08:00", "12:00", 0, project, ""))));

        Assert.Equal(vorher, Snapshot(db, journal, person, monat));
    }

    [Fact]
    public void BuchungInGeschlossenemMonat_WirdAbgewiesen_OhneDatenverlust()
    {
        using var db = new TestDb();
        var person = db.AddPerson("Mia Muster", "mia", "Mitarbeit", "2020-08-01");
        var admin = db.AddPerson("Ada Admin", "admin", "Administration", "2020-01-01");
        var project = db.AddProject();
        db.AddPlan(person, "2020-08-01", Vollzeit);
        var personJournal = JournalFor(db, person, "Mia Muster", "mia", "Mitarbeit", "2020-08-01");
        var adminJournal = JournalFor(db, admin, "Ada Admin", "admin", "Administration", "2020-01-01");
        personJournal.Save(0, new Buchung("2020-08-10", "08:00", "12:00", 0, project, ""));
        var id = db.Connection.ExecuteScalar<int>("select id from entries where owner=@owner", new { owner = person });
        adminJournal.Close(person, new Abschluss("2020-08", true));
        var vorher = Snapshot(db, personJournal, person, "2020-08");

        Assert.Equal("Der Zeitraum enthält einen abgeschlossenen Monat.",
            Meldung(() => personJournal.Save(id, new Buchung("2020-08-10", "09:00", "13:00", 0, project, ""))));
        Assert.Equal(vorher, Snapshot(db, personJournal, person, "2020-08"));

        Assert.Equal("Der Zeitraum enthält einen abgeschlossenen Monat.",
            Meldung(() => personJournal.Save(0, new Buchung("2020-08-11", "08:00", "12:00", 0, project, ""))));
        Assert.Equal(vorher, Snapshot(db, personJournal, person, "2020-08"));

        Assert.Equal("Der Zeitraum enthält einen abgeschlossenen Monat.",
            Meldung(() => personJournal.Delete(id)));
        Assert.Equal(vorher, Snapshot(db, personJournal, person, "2020-08"));
    }

    [Fact]
    public void MonatsabschlussMitOffenemAntrag_OderLaufenderStempeluhr_WirdAbgewiesen()
    {
        using var db = new TestDb();
        var person = db.AddPerson("Mia Muster", "mia", "Mitarbeit", "2020-09-01");
        var admin = db.AddPerson("Ada Admin", "admin", "Administration", "2020-01-01");
        var project = db.AddProject();
        db.AddPlan(person, "2020-09-01", Vollzeit);
        var adminJournal = JournalFor(db, admin, "Ada Admin", "admin", "Administration", "2020-01-01");
        db.AddAbsence(person, "2020-09-10", "2020-09-10", "Ferien", "Beantragt");
        db.AddTimer(person, "2020-09-15", 8 * 60, project);
        var vorher = Snapshot(db, adminJournal, person, "2020-09");

        Assert.Equal("Zuerst offene Anträge oder die laufende Stempeluhr klären.",
            Meldung(() => adminJournal.Close(person, new Abschluss("2020-09", true))));

        Assert.Equal(vorher, Snapshot(db, adminJournal, person, "2020-09"));
        Assert.Equal(0, db.Connection.ExecuteScalar<int>("select count(*) from closings where owner=@owner", new { owner = person }));
    }

    [Fact]
    public void AbwesenheitsUeberschneidung_UndUngueltigeAntraege_WerdenAbgewiesen()
    {
        using var db = new TestDb();
        var person = db.AddPerson("Test Person", "test", "Mitarbeit", "2020-11-01");
        db.AddPlan(person, "2020-11-01", Vollzeit);
        var journal = JournalFor(db, person, "Test Person", "test", "Mitarbeit", "2020-11-01");
        journal.Request(new Antrag("2020-11-02", "2020-11-04", "Ferien", ""));
        var vorher = Snapshot(db, journal, person, "2020-11");

        Assert.Equal("Der Zeitraum überschneidet sich mit einer bestehenden Abwesenheit.",
            Meldung(() => journal.Request(new Antrag("2020-11-03", "2020-11-05", "Krankheit", ""))));
        Assert.Equal(vorher, Snapshot(db, journal, person, "2020-11"));

        Assert.Equal("Abwesenheitsart unbekannt.",
            Meldung(() => journal.Request(new Antrag("2020-11-10", "2020-11-10", "Feiertag", ""))));
        Assert.Equal("Abwesenheitszeitraum ungültig.",
            Meldung(() => journal.Request(new Antrag("2020-10-30", "2020-11-01", "Ferien", ""))));
        Assert.Equal(vorher, Snapshot(db, journal, person, "2020-11"));
    }

    [Fact]
    public void AbwesenheitMitBestehendenBuchungen_WirdNichtBewilligt()
    {
        using var db = new TestDb();
        var person = db.AddPerson("Test Person", "test", "Mitarbeit", "2020-12-01");
        var admin = db.AddPerson("Ada Admin", "admin", "Administration", "2020-01-01");
        var project = db.AddProject();
        db.AddPlan(person, "2020-12-01", Vollzeit);
        var personJournal = JournalFor(db, person, "Test Person", "test", "Mitarbeit", "2020-12-01");
        var adminJournal = JournalFor(db, admin, "Ada Admin", "admin", "Administration", "2020-01-01");
        personJournal.Request(new Antrag("2020-12-02", "2020-12-02", "Ferien", ""));
        var antrag = db.Connection.ExecuteScalar<int>("select id from absences where owner=@owner", new { owner = person });
        db.AddEntry(person, "2020-12-02", 8 * 60, 12 * 60, 0, project);
        var vorher = Snapshot(db, adminJournal, person, "2020-12");

        Assert.Equal("Im Zeitraum bestehen Arbeitsbuchungen. Zuerst durch die betreffende Person klären lassen.",
            Meldung(() => adminJournal.Decide(antrag, "Bewilligt")));

        Assert.Equal(vorher, Snapshot(db, adminJournal, person, "2020-12"));
        Assert.Equal("Beantragt", db.Connection.ExecuteScalar<string>("select status from absences where id=@id", new { id = antrag }));
    }

    [Fact]
    public void UnzulaessigerStatuswechsel_WirdAbgewiesen()
    {
        using var db = new TestDb();
        var person = db.AddPerson("Test Person", "test", "Mitarbeit", "2020-12-01");
        var admin = db.AddPerson("Ada Admin", "admin", "Administration", "2020-01-01");
        db.AddPlan(person, "2020-12-01", Vollzeit);
        var adminJournal = JournalFor(db, admin, "Ada Admin", "admin", "Administration", "2020-01-01");
        db.AddAbsence(person, "2020-12-10", "2020-12-10", "Ferien", "Beantragt");
        var antrag = db.Connection.ExecuteScalar<int>("select id from absences where owner=@owner", new { owner = person });
        adminJournal.Decide(antrag, "Bewilligt");
        var vorher = Snapshot(db, adminJournal, person, "2020-12");

        Assert.Equal("Dieser Statuswechsel ist nicht möglich.",
            Meldung(() => adminJournal.Decide(antrag, "Bewilligt")));

        Assert.Equal(vorher, Snapshot(db, adminJournal, person, "2020-12"));
    }

    [Fact]
    public void ZuLangerText_UndUngueltigesPensum_WerdenAbgewiesen()
    {
        using var db = new TestDb();
        var person = db.AddPerson("Test Person", "test", "Mitarbeit", "2020-07-01");
        var admin = db.AddPerson("Ada Admin", "admin", "Administration", "2020-01-01");
        var project = db.AddProject();
        db.AddPlan(person, "2020-07-01", Vollzeit);
        var journal = JournalFor(db, person, "Test Person", "test", "Mitarbeit", "2020-07-01");
        var adminJournal = JournalFor(db, admin, "Ada Admin", "admin", "Administration", "2020-01-01");
        var vorher = Snapshot(db, journal, person, "2020-07");

        Assert.Equal("Text muss zwischen 0 und 300 Zeichen lang sein.",
            Meldung(() => journal.Save(0, new Buchung("2020-07-06", "08:00", "12:00", 0, project, new string('x', 301)))));

        Assert.Equal("Sieben Tageswerte in Minuten angeben, zusammen höchstens 40 Stunden.",
            Meldung(() => adminJournal.CreatePerson(new Konto("Neu", "neu", "Testpasswort1!", "Mitarbeit", "2020-01-01", 0, [480, 480, 480, 480, 480, 1, 0]))));
        Assert.Equal("Sieben Tageswerte in Minuten angeben, zusammen höchstens 40 Stunden.",
            Meldung(() => adminJournal.CreatePerson(new Konto("Neu", "neu", "Testpasswort1!", "Mitarbeit", "2020-01-01", 0, [480, 480, 480]))));
        Assert.Equal("Passwort benötigt 10 bis 128 Zeichen.",
            Meldung(() => adminJournal.CreatePerson(new Konto("Neu", "neu", "kurz", "Mitarbeit", "2020-01-01", 0, Vollzeit))));

        Assert.Equal(vorher, Snapshot(db, journal, person, "2020-07"));
        Assert.Equal(2, db.Connection.ExecuteScalar<int>("select count(*) from people"));
    }

    [Fact]
    public void DoppelterLogin_WirdAbgewiesen_UndBestehendePersonenBleibenUnveraendert()
    {
        using var db = new TestDb();
        var admin = db.AddPerson("Ada Admin", "admin", "Administration", "2020-01-01");
        db.AddPlan(admin, "2020-01-01", Vollzeit);
        var adminJournal = JournalFor(db, admin, "Ada Admin", "admin", "Administration", "2020-01-01");

        adminJournal.CreatePerson(new Konto("Neu Person", "neu", "Testpasswort1!", "Mitarbeit", "2020-01-01", 0, Vollzeit));
        var vorher = Snapshot(db, adminJournal, admin, "2020-01");

        Assert.Equal("Login bereits vergeben.",
            Meldung(() => adminJournal.CreatePerson(new Konto("Andere Person", "neu", "Testpasswort1!", "Mitarbeit", "2020-01-01", 0, Vollzeit))));

        Assert.Equal(vorher, Snapshot(db, adminJournal, admin, "2020-01"));
    }

    [Fact]
    public void LohnblattFehleingaben_LassenBestehendesBlattUnveraendert()
    {
        using var db = new TestDb();
        var person = db.AddPerson("Lara Lohn", "lara", "Mitarbeit", "2020-05-01");
        var hr = db.AddPerson("Hanna HR", "hr", "HR", "2020-01-01");
        var project = db.AddProject();
        db.AddPlan(person, "2020-05-01", Vollzeit);
        db.AddEntry(person, "2020-05-04", 8 * 60, 16 * 60, 0, project);
        var hrJournal = JournalFor(db, hr, "Hanna HR", "hr", "HR", "2020-01-01");
        var gueltig = new LohnEingabe("Muster AG", "Monatslohn", 6000m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, "", false);
        hrJournal.SaveSlip(person, "2020-05", gueltig);
        var original = hrJournal.ReadSlip(person, "2020-05")!;
        var vorher = Snapshot(db, hrJournal, person, "2020-05");

        Assert.Equal("Lohnmodell unbekannt.",
            Meldung(() => hrJournal.SaveSlip(person, "2020-05", gueltig with { Modell = "Taglohn" })));
        Assert.Equal("Ungültiger Geldbetrag. Maximal zwei Dezimalstellen verwenden.",
            Meldung(() => hrJournal.SaveSlip(person, "2020-05", gueltig with { Ansatz = 6000.001m })));
        Assert.Equal("Text muss zwischen 1 und 100 Zeichen lang sein.",
            Meldung(() => hrJournal.SaveSlip(person, "2020-05", gueltig with { Arbeitgeber = "" })));

        Assert.Equal(vorher, Snapshot(db, hrJournal, person, "2020-05"));
        Assert.Equal(original.Betrag, hrJournal.ReadSlip(person, "2020-05")!.Betrag);
        Assert.Equal(original.Eingabe, hrJournal.ReadSlip(person, "2020-05")!.Eingabe);
    }

    [Fact]
    public void Grenzwerte_MitternachtUnd24Uhr_WerdenKorrektVerbucht()
    {
        using var db = new TestDb();
        var person = db.AddPerson("Test Person", "test", "Mitarbeit", "2020-06-01");
        var project = db.AddProject();
        db.AddPlan(person, "2020-06-01", Vollzeit);
        var journal = JournalFor(db, person, "Test Person", "test", "Mitarbeit", "2020-06-01");

        journal.Save(0, new Buchung("2020-06-02", "00:00", "08:00", 0, project, ""));
        journal.Save(0, new Buchung("2020-06-02", "16:00", "24:00", 0, project, ""));

        var report = Report(journal, person, "2020-06");
        Assert.Equal(2, report.Entries.Length);
        Assert.Equal(960, report.Summary.Actual);
        Assert.Equal(480, report.Days.Single(d => d.Day == "2020-06-02").Delta);
    }
}
