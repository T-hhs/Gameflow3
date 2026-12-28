using backend.model.Formules;

namespace BackendTests.Formules
{
    public sealed class RondeScoreTest
    {
        [Fact]
        public void TestScoreEfficiency()
        {
            //arrange
            MarktSegmentData marktSegment = new MarktSegmentData { OpeningsUren = 12, PersoneelsBezettingsFactor = 0.85, OmzetPerKlant = 22.83 };
            SupermarktParameters parameters = new SupermarktParameters
            { Geld = 100000, Schuld = 250000, WinkelOppervlakte = 900, VulGraad = 97, AantalPersoneel = 13, KlantTevredenheid = 7.8, MarktSegment = MarktSegmentEnum.HardDiscount, DervingsPercentage = 1.5, MarketingBudget = 12000 };
            var supermarktAfgeleiden = SupermarktAfgeleiden.Bereken(parameters, marktSegment);
            //act
            var resultaat = RondeScore.TotaalRondeScore(parameters, marktSegment, supermarktAfgeleiden);
            //assert
            Assert.Equal(6.1, resultaat.ScoreOmzetPerGewerktUur,0.1);
            Assert.Equal(4.6, resultaat.ScoreOmzetPerOppervlakte, 0.1);
            Assert.Equal(10.7, resultaat.Efficiency, 0.1);
            Assert.Equal(2.0,resultaat.ScoreGeld, 0.1);
            Assert.Equal(3.8,resultaat.ScoreSchuld, 0.1);
            Assert.Equal(5.8,resultaat.Financieel, 0.1);
            Assert.Equal(4.7, resultaat.ScoreKlantenPerOppervlakte, 0.1);
            Assert.Equal(9.6, resultaat.ScoreKlanttevredenheid, 0.1);
            Assert.Equal(1.1, resultaat.ScoreMarketingTenOpzichteVanOmzet, 0.1);
            Assert.Equal(15.4, resultaat.KlantVriendelijkheid, 0.1);
            Assert.Equal(1.6, resultaat.ScoreWinstPercentage, 0.1);
            Assert.Equal(5.0, resultaat.ScoreDerving, 0.1);
            Assert.Equal(6.5, resultaat.Succes, 0.1);
            Assert.Equal(38.37, resultaat.Totaal, 0.01);
        }
    }
}
