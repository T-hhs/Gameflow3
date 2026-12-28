namespace backend.model.Formules
{
    public class RondeScore
    {
        public double ScoreOmzetPerGewerktUur {  get; set; }
        public double ScoreOmzetPerOppervlakte {  get; set; }
        public double Efficiency { get; set; }
        public double ScoreGeld {  get; set; }
        public double ScoreSchuld {  get; set; }
        public double Financieel {  get; set; }
        public double ScoreKlantenPerOppervlakte { get; set; }
        public double ScoreKlanttevredenheid { get; set; }
        public double ScoreMarketingTenOpzichteVanOmzet {  get; set; }
        public double KlantVriendelijkheid { get; set; }
        public double ScoreWinstPercentage { get; set; }
        public double ScoreDerving {  get; set; }
        public double Succes {  get; set; }
        public double Totaal {  get; set; }

        private static double BerekenScoreOmzetPerGewerktUur(SupermarktParameters superMarkt, MarktSegmentData marktSegment, SupermarktAfgeleiden afgeleiden)
        {
            double minTarget = 75;
            double maxTarget = 150;
            double OmzetPerGewerktUur = afgeleiden.OmzetPerKwartaal / afgeleiden.PersoneelsBezetting / (0.25 * 365 * marktSegment.OpeningsUren);
            double Score = 10 * (1 - Math.Clamp((OmzetPerGewerktUur - minTarget) / (maxTarget - minTarget) ,0 ,1));
            return Score;
        }

        private static double BerekenScoreOmzetPerOppervlakte(SupermarktParameters superMarkt, MarktSegmentData marktSegment, SupermarktAfgeleiden afgeleiden)
        {
            double minTarget = 0;
            double maxTarget = 1.5;
            double OmzetPerMedewerker = afgeleiden.OmzetPerKwartaal / superMarkt.AantalPersoneel / (0.25 * 365 * superMarkt.WinkelOppervlakte);
            double Score = 10*(1-Math.Clamp((OmzetPerMedewerker-minTarget)/(maxTarget-minTarget),0,1));
            return Score;
        }

        private static double BerekenScoreGeld(SupermarktParameters superMarkt, MarktSegmentData marktSegment, SupermarktAfgeleiden afgeleiden)
        {
            double Score = 10 * Math.Clamp(superMarkt.Geld / 500000,0,1);
            return Score;
        }

        private static double BerekenScoreSchuld(SupermarktParameters superMarkt, MarktSegmentData marktSegment, SupermarktAfgeleiden afgeleiden)
        {
            double Score = 5.0 * Math.Clamp(1 - (superMarkt.Schuld / 1000000), 0, 1);
            return Score;
        }

        private static double BerekenScoreKlantenPerOppervlakte(SupermarktParameters superMarkt, MarktSegmentData marktSegment, SupermarktAfgeleiden afgeleiden)
        {
            double minTarget = 0.45;
            double maxTarget = 0.7;
            double Score = 5 * (1 - Math.Clamp((afgeleiden.KlantenPerDag / superMarkt.WinkelOppervlakte - minTarget)/(maxTarget-minTarget),0,1));
            return Score;
        }

        private static double BerekenScoreKlanttevredenheid(SupermarktParameters superMarkt, MarktSegmentData marktSegment, SupermarktAfgeleiden afgeleiden)
        {
            double minTarget = 7.5;
            double maxTarget = 9.0;
            double Score = 12 * (1 - Math.Clamp((superMarkt.KlantTevredenheid-minTarget)/(maxTarget-minTarget),0,1));
            return Score;
        }

        private static double BerekenScoreMarketingTenOpzichteVanOmzet(SupermarktParameters superMarkt, MarktSegmentData marktSegment, SupermarktAfgeleiden afgeleiden)
        {
            double minTarget = 0.0025;
            double maxTarget = 0.005;
            double marketingPercentage = (superMarkt.MarketingBudget / 4) / afgeleiden.OmzetPerKwartaal;
            double Score = 3 * Math.Clamp((marketingPercentage - minTarget)/(maxTarget - minTarget),0,1);
            return Score;
        }


        private static double BerekenWinstPercentageScore(SupermarktParameters superMarkt, MarktSegmentData marktSegment, SupermarktAfgeleiden afgeleiden)
        {
            double minTarget = 0.1;
            double maxTarget = 0.2;
            double Score = 10 * Math.Clamp(((afgeleiden.WinstPerKwartaal / afgeleiden.OmzetPerKwartaal) - minTarget) / (maxTarget - minTarget), 0,1);
            return Score;
        }

        private static double BerekenScoreDerving(SupermarktParameters superMarkt, MarktSegmentData marktSegment, SupermarktAfgeleiden afgeleiden)
        {
            double minTarget = 0.015;
            double maxTarget = 0.030;
            double Score = 5 * (1 - Math.Clamp((superMarkt.DervingsPercentage/100.0 - minTarget) /(maxTarget- minTarget),0,1));
            return Score;
        }

        public static RondeScore TotaalRondeScore(SupermarktParameters superMarkt, MarktSegmentData marktSegment, SupermarktAfgeleiden afgeleiden)
        {
            var Resultaat = new RondeScore();
            Resultaat.ScoreOmzetPerGewerktUur = BerekenScoreOmzetPerGewerktUur(superMarkt, marktSegment, afgeleiden);
            Resultaat.ScoreOmzetPerOppervlakte = BerekenScoreOmzetPerOppervlakte(superMarkt, marktSegment, afgeleiden);
            Resultaat.Efficiency = Resultaat.ScoreOmzetPerGewerktUur + Resultaat.ScoreOmzetPerOppervlakte;

            Resultaat.ScoreGeld = BerekenScoreGeld(superMarkt, marktSegment, afgeleiden);
            Resultaat.ScoreSchuld = BerekenScoreSchuld(superMarkt, marktSegment, afgeleiden);
            Resultaat.Financieel = Resultaat.ScoreGeld + Resultaat.ScoreSchuld;

            Resultaat.ScoreKlantenPerOppervlakte = BerekenScoreKlantenPerOppervlakte(superMarkt, marktSegment, afgeleiden);
            Resultaat.ScoreKlanttevredenheid = BerekenScoreKlanttevredenheid(superMarkt, marktSegment, afgeleiden);
            Resultaat.ScoreMarketingTenOpzichteVanOmzet = BerekenScoreMarketingTenOpzichteVanOmzet(superMarkt, marktSegment, afgeleiden);
            Resultaat.KlantVriendelijkheid = Resultaat.ScoreKlantenPerOppervlakte + Resultaat.ScoreKlanttevredenheid + Resultaat.ScoreMarketingTenOpzichteVanOmzet;

            Resultaat.ScoreWinstPercentage = BerekenWinstPercentageScore(superMarkt, marktSegment, afgeleiden);
            Resultaat.ScoreDerving = BerekenScoreDerving(superMarkt, marktSegment, afgeleiden);
            Resultaat.Succes = Resultaat.ScoreWinstPercentage + Resultaat.ScoreDerving;

            Resultaat.Totaal = Resultaat.Efficiency + Resultaat.Financieel + Resultaat.KlantVriendelijkheid + Resultaat.Succes;
            return Resultaat;
        }
    }
}
