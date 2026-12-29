using backend.model.Formules;

namespace BackendTests.Formules
{
    public sealed class DoelenScoreTest
    {
        [Fact]
        public void TestDoelenScoreEersteRonde()
        {
            //arrange
            MarktSegmentData marktSegment = new MarktSegmentData { OpeningsUren = 12, PersoneelsBezettingsFactor = 0.85, OmzetPerKlant = 22.83 };
            SupermarktParameters parameters = new SupermarktParameters
            { Geld = 100000, Schuld = 250000, WinkelOppervlakte = 900, VulGraad = 97, AantalPersoneel = 13, KlantTevredenheid = 7.8, MarktSegment = MarktSegmentEnum.HardDiscount, DervingsPercentage = 1.5, MarketingBudget = 12000 };
            var huidige = new RondeData(parameters, marktSegment);
            //act
            var resultaat = DoelenScore.TotaalDoelenScore(huidige, null);
            //assert
            Assert.Equal(7.0, resultaat.DoelFinincieelBalans, 0.1);
            Assert.Equal(0.0, resultaat.DoelOmzetGroei, 0.1);
            Assert.Equal(0.0, resultaat.DoelBetrouwbaarheid, 0.1);
            Assert.Equal(10.0, resultaat.DoelNaamsbekendheid, 0.1);
            Assert.Equal(9.1, resultaat.DoelVeiligheid, 0.1);
            Assert.Equal(0.8, resultaat.DoelGrootte, 0.1);
            Assert.Equal(26.97, resultaat.DoelScore, 0.01);
        }

        [Fact]
        public void TestDoelenScoreTweedeRonde()
        {
            //arrange
            MarktSegmentData vorigeMarktSegment = new MarktSegmentData { OpeningsUren = 12, PersoneelsBezettingsFactor = 0.85, OmzetPerKlant = 22.83 };
            SupermarktParameters vorigeParameters = new SupermarktParameters
            { Geld = 100000, Schuld = 250000, WinkelOppervlakte = 800, VulGraad = 97, AantalPersoneel = 13, KlantTevredenheid = 7.5, MarktSegment = MarktSegmentEnum.HardDiscount, DervingsPercentage = 1.5, MarketingBudget = 12000 };
            var vorige = new RondeData(vorigeParameters, vorigeMarktSegment);

            MarktSegmentData marktSegment = new MarktSegmentData { OpeningsUren = 12, PersoneelsBezettingsFactor = 0.85, OmzetPerKlant = 22.83 };
            SupermarktParameters parameters = new SupermarktParameters
            { Geld = 100000, Schuld = 250000, WinkelOppervlakte = 900, VulGraad = 97, AantalPersoneel = 13, KlantTevredenheid = 7.8, MarktSegment = MarktSegmentEnum.HardDiscount, DervingsPercentage = 1.5, MarketingBudget = 12000 };
            var huidige = new RondeData(parameters, marktSegment);

            //act
            var resultaat = DoelenScore.TotaalDoelenScore(huidige, vorige);

            //assert
            Assert.Equal(7.0, resultaat.DoelFinincieelBalans, 0.1);
            Assert.Equal(2.1, resultaat.DoelOmzetGroei, 0.1);
            Assert.Equal(7.0, resultaat.DoelBetrouwbaarheid, 0.1);
            Assert.Equal(10.0, resultaat.DoelNaamsbekendheid, 0.1);
            Assert.Equal(9.1, resultaat.DoelVeiligheid, 0.1);
            Assert.Equal(0.8, resultaat.DoelGrootte, 0.1);
            Assert.Equal(36.09, resultaat.DoelScore, 0.01);
        }
    }
}
