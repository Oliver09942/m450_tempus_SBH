
namespace Tempus.Core.Tests;

public class ArbeitszeitTests
{
    [Theory]
    [InlineData("2026-11-25", 2026, 11, 25)]
    [InlineData("2000-01-01", 2000, 1, 1)]
    [InlineData("2099-12-31", 2099, 12, 31)]
    public void Datum_AkzeptiertGueltigesIsoDatum(string text, int year, int month, int day)
    {
        Assert.Equal(new DateOnly(year, month, day), Arbeitszeit.Datum(text));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("25.11.2026")]
    [InlineData("2026-1-5")]
    [InlineData("1999-12-31")]
    [InlineData("2100-01-01")]
    [InlineData("2026-02-30")]
    public void Datum_LehntUngueltigeWerteAb(string? text)
    {
        Assert.Throws<Fachfehler>(() => Arbeitszeit.Datum(text));
    }

    [Theory]
    [InlineData("00:00", 0)]
    [InlineData("08:15", 495)]
    [InlineData("23:59", 1439)]
    public void Minute_LiestZeitInMinuten(string text, int expected)
    {
        Assert.Equal(expected, Arbeitszeit.Minute(text));
    }

    [Fact]
    public void Minute_AkzeptiertTagesendeNurExplizit()
    {
        Assert.Equal(1440, Arbeitszeit.Minute("24:00", tagesende: true));
        Assert.Throws<Fachfehler>(() => Arbeitszeit.Minute("24:00"));
        Assert.Throws<Fachfehler>(() => Arbeitszeit.Minute("24:00", tagesende: false));
    }

    [Theory]
    [InlineData("8:00")]
    [InlineData("08:5")]
    [InlineData("25:00")]
    [InlineData("ab")]
    public void Minute_LehntUngueltigeZeitenAb(string text)
    {
        Assert.Throws<Fachfehler>(() => Arbeitszeit.Minute(text));
    }

    [Theory]
    [InlineData(480, 1020, 45, 495)]
    [InlineData(0, 1440, 0, 1440)]
    [InlineData(360, 720, 30, 330)]
    public void Netto_ZiehtPauseAb(int von, int bis, int pause, int expected)
    {
        Assert.Equal(expected, Arbeitszeit.Netto(von, bis, pause));
    }

    [Theory]
    [InlineData(480, 480, 0)]
    [InlineData(600, 480, 0)]
    [InlineData(0, 1441, 0)]
    [InlineData(480, 1020, -1)]
    [InlineData(480, 1020, 540)]
    public void Netto_LehntUnplausibleWerteAb(int von, int bis, int pause)
    {
        Assert.Throws<Fachfehler>(() => Arbeitszeit.Netto(von, bis, pause));
    }

    [Theory]
    [InlineData(2026, 11, 23, 0)]
    [InlineData(2026, 11, 24, 1)]
    [InlineData(2026, 11, 25, 2)]
    [InlineData(2026, 11, 26, 3)]
    [InlineData(2026, 11, 27, 4)]
    [InlineData(2026, 11, 28, 5)]
    [InlineData(2026, 11, 29, 6)]
    public void Wochentag_ZaehltAbMontagNull(int year, int month, int day, int expected)
    {
        Assert.Equal(expected, Arbeitszeit.Wochentag(new DateOnly(year, month, day)));
    }

    [Theory]
    [InlineData(480, 480, null, 480, 0, 0)]
    [InlineData(480, 420, null, 480, 0, -60)]
    [InlineData(480, 540, null, 480, 0, 60)]
    [InlineData(0, 60, null, 0, 0, 60)]
    [InlineData(480, 0, "Ferien", 480, 480, 0)]
    [InlineData(480, 0, "Krankheit", 480, 480, 0)]
    [InlineData(360, 0, "Ferien", 360, 360, 0)]
    [InlineData(0, 0, "Ferien", 0, 0, 0)]
    [InlineData(480, 0, "Unbezahlter Urlaub", 0, 0, 0)]
    [InlineData(480, 0, "Sabbatical", 0, 0, 0)]
    [InlineData(480, 0, "Gleitzeitabbau", 480, 0, -480)]
    [InlineData(480, 240, "Gleitzeitabbau", 480, 0, -240)]
    public void Berechne_LiefertSollGutschriftUndTagesdifferenz(
        int plan, int arbeit, string? absenz, int soll, int gutschrift, int differenz)
    {
        var wert = Arbeitszeit.Berechne(plan, arbeit, absenz);

        Assert.Equal(new Tageswert(plan, soll, arbeit, gutschrift, differenz), wert);
    }
}
