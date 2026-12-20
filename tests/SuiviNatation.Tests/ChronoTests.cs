using SuiviNatation.Services;

namespace SuiviNatation.Tests;

public class ChronoTests
{
    [Theory]
    [InlineData("1:02.45", 0, 1, 2, 450)]
    [InlineData("28.73", 0, 0, 28, 730)]
    [InlineData("28,73", 0, 0, 28, 730)]
    [InlineData("59", 0, 0, 59, 0)]
    [InlineData("1:05.3", 0, 1, 5, 300)]
    [InlineData(" 2:10 ", 0, 2, 10, 0)]
    [InlineData("75:00", 1, 15, 0, 0)]
    public void TryParse_accepte_les_formats_courants(string saisie, int h, int min, int s, int ms)
    {
        bool ok = Chrono.TryParse(saisie, out TimeSpan temps);

        Assert.True(ok);
        Assert.Equal(new TimeSpan(0, h, min, s, ms), temps);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    [InlineData("abc")]
    [InlineData("1:75")]
    [InlineData("1:02:03")]
    [InlineData("0")]
    [InlineData("0:00.00")]
    [InlineData("-1:00")]
    public void TryParse_refuse_les_saisies_invalides(string? saisie)
    {
        Assert.False(Chrono.TryParse(saisie, out _));
    }

    [Theory]
    [InlineData(0, 1, 2, 450, "1:02.45")]
    [InlineData(0, 0, 28, 730, "28.73")]
    [InlineData(0, 0, 5, 0, "5.00")]
    [InlineData(1, 15, 0, 0, "75:00.00")]
    public void Formater_produit_le_format_natation(int h, int min, int s, int ms, string attendu)
    {
        Assert.Equal(attendu, Chrono.Formater(new TimeSpan(0, h, min, s, ms)));
    }

    [Fact]
    public void Formater_puis_TryParse_redonne_le_meme_temps()
    {
        var temps = new TimeSpan(0, 0, 3, 7, 120);

        Assert.True(Chrono.TryParse(Chrono.Formater(temps), out TimeSpan relu));
        Assert.Equal(temps, relu);
    }
}
