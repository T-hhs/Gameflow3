using System.Diagnostics;

namespace backend.model.Formules
{
    public class DoelenScore
    {
        public double DoelFinincieelBalans { get; set; }
        public double DoelOmzetGroei { get; set; }
        public double DoelBetrouwbaarheid { get; set; }
        public double DoelNaamsbekendheid { get; set; }
        public double DoelVeiligheid {  get; set; }
        public double DoelGrootte {  get; set; }
        public double DoelScore { get; set; }

        private static double BerekenFinancieelBalansScore(RondeData huidige)
        {
            double minTarget = -500000;
            double maxTarget = 0;
            double resultaat = 10 * (Math.Clamp(((huidige.Supermarkt.Geld - huidige.Supermarkt.Schuld) - minTarget) / (maxTarget - minTarget),0,1));
            return resultaat;
        }

        private static double BerekenOmzetGroeiScore(RondeData huidige, RondeData? vorige)
        {
            if (vorige == null) return 0;
            double resultaat = 10 * (Math.Clamp((huidige.Afgeleiden.WinstPerKwartaal - vorige.Afgeleiden.WinstPerKwartaal)/vorige.Afgeleiden.WinstPerKwartaal, 0, 1));
            return resultaat;
        }
        private static double BerekenBetrouwbaarheidScore(RondeData huidige, RondeData? vorige)
        {
            if (vorige == null) return 0;
            double huidigeRonde = RondeScore.TotaalRondeScore(huidige).Totaal;
            double vorigeRonde = RondeScore.TotaalRondeScore(vorige).Totaal;
            double resultaat = 10 * (1 - Math.Clamp((Math.Abs(huidigeRonde - vorigeRonde)) / 10, 0, 1)); ;
            return resultaat;
        }
        private static double BerekenNaamsbekendheidScore(RondeData huidige)
        {
            double minTarget = 8;
            double maxTarget = 14;
            double resultaat = 10 * (1 - Math.Clamp(((huidige.Supermarkt.MarketingBudget/4/huidige.Afgeleiden.KlantenPerDag) - minTarget )/ (maxTarget - minTarget), 0, 1));
            return resultaat;
        }
        private static double BerekenVeiligheidScore(RondeData huidige)
        {
            double minTarget = 1500;
            double maxTarget = 4000;
            double resultaat = 10 * (1 - Math.Clamp(((huidige.Supermarkt.DervingsPercentage / 100 * huidige.Afgeleiden.OmzetPerKwartaal / huidige.Afgeleiden.PersoneelsBezetting) - minTarget) / (maxTarget - minTarget), 0, 1));
            return resultaat;
        }
        private static double BerekenGrootteScore(RondeData huidige)
        {
            double minTarget = 500000;
            double maxTarget = 5000000;
            double resultaat = 10 * (Math.Clamp((huidige.Afgeleiden.OmzetPerKwartaal - minTarget) / (maxTarget - minTarget) ,0 ,1));
            return resultaat;
        }
        public static DoelenScore TotaalDoelenScore(RondeData huidige, RondeData? vorige)
        {
            var Resultaat = new DoelenScore();
            Resultaat.DoelFinincieelBalans = BerekenFinancieelBalansScore(huidige);
            Resultaat.DoelOmzetGroei = BerekenOmzetGroeiScore(huidige, vorige);
            Resultaat.DoelBetrouwbaarheid = BerekenBetrouwbaarheidScore(huidige, vorige);
            Resultaat.DoelNaamsbekendheid = BerekenNaamsbekendheidScore(huidige);
            Resultaat.DoelVeiligheid = BerekenVeiligheidScore(huidige);
            Resultaat.DoelGrootte = BerekenGrootteScore(huidige);
            Resultaat.DoelScore = Resultaat.DoelFinincieelBalans + Resultaat.DoelOmzetGroei + Resultaat.DoelBetrouwbaarheid + Resultaat.DoelNaamsbekendheid + Resultaat.DoelVeiligheid + Resultaat.DoelGrootte;
            return Resultaat;
        }
    }
}
