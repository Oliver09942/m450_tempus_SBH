
namespace Tempus.Core.Tests;

public class LohnTests
{
    static LohnEingabe Eingabe(
        string modell = "Stundenlohn",
        decimal ansatz = 0m,
        decimal korrektur = 0m,
        decimal zulagen = 0m,
        decimal sozialbeitraege = 0m,
        decimal pensionskasse = 0m,
        decimal versicherung = 0m,
        decimal steuer = 0m,
        decimal weitere = 0m,
        bool definitiv = false)
        => new("Muster AG", modell, ansatz, korrektur, zulagen, sozialbeitraege, pensionskasse, versicherung, steuer, weitere, "", definitiv);

    [Fact]
    public void Stundenlohn_RechnetBasisBruttoAbzuegeUndNettoInChf()
    {
        var x = Eingabe(ansatz: 60m, korrektur: 50m, zulagen: 25m, sozialbeitraege: 30.50m,
            pensionskasse: 20m, versicherung: 10m, steuer: 40m, weitere: 5m);

        var betrag = Lohn.Berechne(x, 480);

        Assert.Equal(new LohnBetrag(480, 480.00m, 555.00m, 105.50m, 449.50m), betrag);
    }

    [Theory]
    [InlineData(20, 30, 10)]
    [InlineData(40, 15, 10)]
    [InlineData(45, 20, 15)]
    public void Stundenlohn_RechnetMinutenAnteilig(decimal ansatz, int minuten, decimal erwartet)
    {
        var betrag = Lohn.Berechne(Eingabe(ansatz: ansatz), minuten);

        Assert.Equal(erwartet, betrag.Basis);
    }

    [Fact]
    public void Stundenlohn_RundetBasisEinmalAufZweiDezimalstellen()
    {
        var betrag = Lohn.Berechne(Eingabe(ansatz: 33.33m), 7);

        Assert.Equal(3.89m, betrag.Basis);
    }

    [Fact]
    public void Stundenlohn_RundetHalbCHFAufwaerts()
    {
        var betrag = Lohn.Berechne(Eingabe(ansatz: 0.01m), 30);

        Assert.Equal(0.01m, betrag.Basis);
    }

    [Fact]
    public void Monatslohn_VerwendetDenVereinbartenBetragUnabhaengigVonMinuten()
    {
        var x = Eingabe("Monatslohn", ansatz: 5000m, korrektur: -1000m, sozialbeitraege: 1000m);

        var mitNull = Lohn.Berechne(x, 0);
        var mitVielen = Lohn.Berechne(x, 9999);

        Assert.Equal(new LohnBetrag(0, 5000.00m, 4000.00m, 1000.00m, 3000.00m), mitNull);
        Assert.Equal(new LohnBetrag(9999, 5000.00m, 4000.00m, 1000.00m, 3000.00m), mitVielen);
    }

    [Fact]
    public void NegativeKorrektur_IstErlaubtSolangeBruttoPositivBleibt()
    {
        var betrag = Lohn.Berechne(Eingabe("Monatslohn", ansatz: 1000m, korrektur: -200m), 0);

        Assert.Equal(new LohnBetrag(0, 1000.00m, 800.00m, 0m, 800.00m), betrag);
    }

    [Fact]
    public void AbzuegeInHoeheDesBruttos_ErgebenNettoNull()
    {
        var betrag = Lohn.Berechne(Eingabe("Monatslohn", ansatz: 1000m, steuer: 1000m), 0);

        Assert.Equal(0m, betrag.Netto);
    }

    [Fact]
    public void UnbekanntesLohnmodell_WirdAbgelehnt()
    {
        Assert.Throws<Fachfehler>(() => Lohn.Berechne(Eingabe("Fixlohn", ansatz: 100m), 60));
    }

    [Fact]
    public void NegativeMinuten_WerdenAbgelehnt()
    {
        Assert.Throws<Fachfehler>(() => Lohn.Berechne(Eingabe(ansatz: 100m), -1));
    }

    [Fact]
    public void MehrAlsZweiDezimalstellen_WerdenAbgelehnt()
    {
        Assert.Throws<Fachfehler>(() => Lohn.Berechne(Eingabe(ansatz: 10.001m), 60));
    }

    [Fact]
    public void NegativeAbzuegeOderZulagen_WerdenAbgelehnt()
    {
        Assert.Throws<Fachfehler>(() => Lohn.Berechne(Eingabe(zulagen: -0.01m), 60));
        Assert.Throws<Fachfehler>(() => Lohn.Berechne(Eingabe(sozialbeitraege: -0.01m), 60));
    }

    [Fact]
    public void KorrekturenUeberDemBrutto_WerdenAbgelehnt()
    {
        Assert.Throws<Fachfehler>(() => Lohn.Berechne(Eingabe("Monatslohn", ansatz: 5000m, korrektur: -6000m), 0));
    }

    [Fact]
    public void AbzuegeUeberDemBrutto_WerdenAbgelehnt()
    {
        Assert.Throws<Fachfehler>(() => Lohn.Berechne(Eingabe("Monatslohn", ansatz: 1000m, steuer: 1000.01m), 0));
    }

    [Fact]
    public void BetraegeAusserhalbDesBereichs_WerdenAbgelehnt()
    {
        Assert.Throws<Fachfehler>(() => Lohn.Berechne(Eingabe(ansatz: 1000000.01m), 60));
        Assert.Throws<Fachfehler>(() => Lohn.Berechne(Eingabe(ansatz: -0.01m), 60));
    }
}
