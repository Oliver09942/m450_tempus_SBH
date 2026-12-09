using Tempus.Core;

namespace Tempus.Core.Tests;

public class ValidierungTests
{
    static string Meldung(Action aktion)
    {
        var fehler = Assert.Throws<Fachfehler>(aktion);
        return fehler.Message;
    }

    [Fact]
    public void Datum_MeldetGueltigenBereich()
    {
        Assert.Equal("Bitte ein gültiges Datum zwischen 2000 und 2099 wählen.", Meldung(() => Arbeitszeit.Datum("31.12.2026")));
        Assert.Equal("Bitte ein gültiges Datum zwischen 2000 und 2099 wählen.", Meldung(() => Arbeitszeit.Datum("1999-12-31")));
    }

    [Fact]
    public void Zeit_MeldetErwartetesFormat()
    {
        Assert.Equal("Zeit bitte als HH:mm eingeben.", Meldung(() => Arbeitszeit.Minute("8.00")));
        Assert.Equal("Zeit bitte als HH:mm eingeben.", Meldung(() => Arbeitszeit.Minute("24:00")));
    }

    [Fact]
    public void EndeVorOderGleichBeginn_MeldetUrsache()
    {
        Assert.Equal("Das Ende muss am selben Tag nach dem Beginn liegen.", Meldung(() => Arbeitszeit.Netto(600, 480, 0)));
        Assert.Equal("Das Ende muss am selben Tag nach dem Beginn liegen.", Meldung(() => Arbeitszeit.Netto(480, 480, 0)));
        Assert.Equal("Das Ende muss am selben Tag nach dem Beginn liegen.", Meldung(() => Arbeitszeit.Netto(-1, 480, 0)));
        Assert.Equal("Das Ende muss am selben Tag nach dem Beginn liegen.", Meldung(() => Arbeitszeit.Netto(480, 1441, 0)));
    }

    [Fact]
    public void UnplausiblePause_MeldetUrsache()
    {
        Assert.Equal("Die Pause muss kürzer als die erfasste Zeit sein.", Meldung(() => Arbeitszeit.Netto(480, 720, 240)));
        Assert.Equal("Die Pause muss kürzer als die erfasste Zeit sein.", Meldung(() => Arbeitszeit.Netto(480, 720, 241)));
        Assert.Equal("Die Pause muss kürzer als die erfasste Zeit sein.", Meldung(() => Arbeitszeit.Netto(480, 720, -1)));
    }

    [Fact]
    public void PauseGrenzwert_KnappUnterDerArbeitszeit_IstGueltig()
    {
        Assert.Equal(1, Arbeitszeit.Netto(480, 721, 240));
    }

    [Fact]
    public void Lohn_UnbekanntesModell_MeldetUrsache()
    {
        var x = new LohnEingabe("Muster AG", "Taglohn", 100m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, "", false);

        Assert.Equal("Lohnmodell unbekannt.", Meldung(() => Lohn.Berechne(x, 60)));
    }

    [Fact]
    public void Lohn_UngueltigerGeldbetrag_MeldetUrsache()
    {
        var x = new LohnEingabe("Muster AG", "Stundenlohn", 10.001m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, "", false);

        Assert.Equal("Ungültiger Geldbetrag. Maximal zwei Dezimalstellen verwenden.", Meldung(() => Lohn.Berechne(x, 60)));
    }

    [Fact]
    public void Lohn_NegativeAbzuegeOderZulagen_MeldetUrsache()
    {
        var zulage = new LohnEingabe("Muster AG", "Stundenlohn", 100m, 0m, -0.01m, 0m, 0m, 0m, 0m, 0m, "", false);
        var abzug = new LohnEingabe("Muster AG", "Stundenlohn", 100m, 0m, 0m, -0.01m, 0m, 0m, 0m, 0m, "", false);

        Assert.Equal("Ungültiger Geldbetrag. Maximal zwei Dezimalstellen verwenden.", Meldung(() => Lohn.Berechne(zulage, 60)));
        Assert.Equal("Ungültiger Geldbetrag. Maximal zwei Dezimalstellen verwenden.", Meldung(() => Lohn.Berechne(abzug, 60)));
    }

    [Fact]
    public void Lohn_AbzuegeUeberBrutto_MeldetUrsache()
    {
        var x = new LohnEingabe("Muster AG", "Monatslohn", 1000m, 0m, 0m, 0m, 0m, 0m, 1000.01m, 0m, "", false);

        Assert.Equal("Abzüge oder Korrekturen übersteigen den Bruttolohn.", Meldung(() => Lohn.Berechne(x, 0)));
    }

    [Fact]
    public void Lohn_NegativeMinuten_MeldetUrsache()
    {
        var x = new LohnEingabe("Muster AG", "Stundenlohn", 100m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, "", false);

        Assert.Equal("Ungültiger Geldbetrag. Maximal zwei Dezimalstellen verwenden.", Meldung(() => Lohn.Berechne(x, -1)));
    }

    [Fact]
    public void Tagesende24Uhr_IstAlsGrenzwertZulaessig()
    {
        Assert.Equal(1440, Arbeitszeit.Minute("24:00", tagesende: true));
        Assert.Equal(480, Arbeitszeit.Netto(960, 1440, 0));
    }
}
