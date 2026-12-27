namespace backend.model.Formules
{
    public class SupermarktAfgeleiden
    {
        public double PersoneelsBezetting {  get; set; }
        public double KlantenPerDag {  get; set; }
        public double OmzetPerKwartaal {  get; set; }
        public double KostenPerKwartaal { get; set; }
        public double WinstPerKwartaal { get; set; }
        public double WinstPercentage {  get; set; }

        private static double BerekenPersoneelsBezetting(SupermarktParameters superMarkt, MarktSegmentData marktSegment)
        {
            double waarde = 5.0 * Math.Pow(superMarkt.WinkelOppervlakte / 300, 0.4) * Math.Pow((double)superMarkt.AantalPersoneel / 8, 0.3) * marktSegment.PersoneelsBezettingsFactor * Math.Pow(marktSegment.OpeningsUren / 12, 0.3);
            return waarde;
        }

        private static double BerekenKlantenPerDag(SupermarktParameters superMarkt, MarktSegmentData marktSegment, double personeelsBezetting)
        {
            double waarde = 250 * Math.Pow(superMarkt.WinkelOppervlakte / 300, 0.45) * (superMarkt.KlantTevredenheid / 8) * Math.Pow(superMarkt.MarketingBudget / 6000, 0.1) * Math.Pow(personeelsBezetting / 8, 0.4);
            return waarde;
        }

        private static double BerekenenOmzetPerKwartaal(SupermarktParameters superMarkt, MarktSegmentData marktSegment, double klantenPerDag)
        {
            double waarde = (klantenPerDag * (marktSegment.OmzetPerKlant * Math.Pow(superMarkt.KlantTevredenheid/8, 0.2)) * 365) / 4;
            return waarde;
        }

        private static double BerekenenKostenPerKwartaal(SupermarktParameters superMarkt, MarktSegmentData marktSegment, double omzetPerKwartaal, double personeelsBezetting)
        {
            double waarde = omzetPerKwartaal * 0.7 + ((double)personeelsBezetting * 120 * 90) + (superMarkt.WinkelOppervlakte * 15) + (omzetPerKwartaal * 0.05) + (superMarkt.MarketingBudget / 4) + (omzetPerKwartaal * (superMarkt.DervingsPercentage/100)) + (superMarkt.Geld * 0.05);
            return waarde;
        }

        private static double BerekenenWinstPerKwartaal(double omzetPerKwartaal, double kostenPerKwartaal)
        {
            double waarde = omzetPerKwartaal - kostenPerKwartaal;
            return waarde;
        }

        private static double BerekenenWinstPercentage(double winstPerKwartaal, double omzetPerKwartaal)
        {
            double waarde = winstPerKwartaal / omzetPerKwartaal;
            return waarde;
        }

        public static SupermarktAfgeleiden Bereken(SupermarktParameters superMarkt, MarktSegmentData marktSegment)
        {
            var resultaat = new SupermarktAfgeleiden();
            resultaat.PersoneelsBezetting = BerekenPersoneelsBezetting(superMarkt, marktSegment);
            resultaat.KlantenPerDag = BerekenKlantenPerDag(superMarkt, marktSegment, resultaat.PersoneelsBezetting);
            resultaat.OmzetPerKwartaal = BerekenenOmzetPerKwartaal(superMarkt, marktSegment, resultaat.KlantenPerDag);
            resultaat.KostenPerKwartaal = BerekenenKostenPerKwartaal(superMarkt, marktSegment, resultaat.OmzetPerKwartaal, resultaat.PersoneelsBezetting);
            resultaat.WinstPerKwartaal = BerekenenWinstPerKwartaal(resultaat.OmzetPerKwartaal, resultaat.KostenPerKwartaal);
            resultaat.WinstPercentage = BerekenenWinstPercentage(resultaat.WinstPerKwartaal, resultaat.OmzetPerKwartaal);
            return resultaat;
        }
    }
}
