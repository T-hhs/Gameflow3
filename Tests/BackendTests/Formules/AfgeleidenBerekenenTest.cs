using backend.model.Formules;
using System;
using System.Collections.Generic;
using System.Text;

namespace BackendTests.Formules
{
    public sealed class AfgeleidenBerekenenTest
    {
        [Fact]
        public void TestBerekeningHardDiscount()
        {
            // ARRANGE
            MarktSegmentData marktSegment = new MarktSegmentData { OpeningsUren = 12, PersoneelsBezettingsFactor = 0.85, OmzetPerKlant = 22.83 };
            SupermarktParameters parameters = new SupermarktParameters 
            { Geld = 100000, Schuld = 250000, WinkelOppervlakte = 900, VulGraad = 97, AantalPersoneel = 13, KlantTevredenheid = 7.8, MarktSegment = MarktSegmentEnum.HardDiscount, DervingsPercentage = 1.5, MarketingBudget = 12000};

            // ACT
            var resulaat = SupermarktAfgeleiden.Bereken(parameters, marktSegment);

            // ASSERT
            Assert.Equal(7.63, resulaat.PersoneelsBezetting, 0.01f);
            Assert.Equal(420, resulaat.KlantenPerDag, 1f);
            Assert.Equal(871070, resulaat.OmzetPerKwartaal, 1f);
            Assert.Equal(770267, resulaat.KostenPerKwartaal, 1f);
            Assert.Equal(100803, resulaat.WinstPerKwartaal, 1f);
            Assert.Equal(0.116, resulaat.WinstPercentage, 0.001f);
        }
    }
}
