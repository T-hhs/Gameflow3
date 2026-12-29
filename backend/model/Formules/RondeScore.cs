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

        private static double BerekenScoreOmzetPerGewerktUur(RondeData data)
        {
            double minTarget = 75;
            double maxTarget = 150;
            double OmzetPerGewerktUur = data.Afgeleiden.OmzetPerKwartaal / data.Afgeleiden.PersoneelsBezetting / (0.25 * 365 * data.MarktSegment.OpeningsUren);
            double Score = 10 * (1 - Math.Clamp((OmzetPerGewerktUur - minTarget) / (maxTarget - minTarget) ,0 ,1));
            return Score;
        }

        private static double BerekenScoreOmzetPerOppervlakte(RondeData data)
        {
            double minTarget = 0;
            double maxTarget = 1.5;
            double OmzetPerMedewerker = data.Afgeleiden.OmzetPerKwartaal / data.Supermarkt.AantalPersoneel / (0.25 * 365 * data.Supermarkt.WinkelOppervlakte);
            double Score = 10*(1-Math.Clamp((OmzetPerMedewerker-minTarget)/(maxTarget-minTarget),0,1));
            return Score;
        }

        private static double BerekenScoreGeld(RondeData data)
        {
            double Score = 10 * Math.Clamp(data.Supermarkt.Geld / 500000,0,1);
            return Score;
        }

        private static double BerekenScoreSchuld(RondeData data)
        {
            double Score = 5.0 * Math.Clamp(1 - (data.Supermarkt.Schuld / 1000000), 0, 1);
            return Score;
        }

        private static double BerekenScoreKlantenPerOppervlakte(RondeData data)
        {
            double minTarget = 0.45;
            double maxTarget = 0.7;
            double Score = 5 * (1 - Math.Clamp((data.Afgeleiden.KlantenPerDag / data.Supermarkt.WinkelOppervlakte - minTarget)/(maxTarget-minTarget),0,1));
            return Score;
        }

        private static double BerekenScoreKlanttevredenheid(RondeData data)
        {
            double minTarget = 7.5;
            double maxTarget = 9.0;
            double Score = 12 * (1 - Math.Clamp((data.Supermarkt.KlantTevredenheid-minTarget)/(maxTarget-minTarget),0,1));
            return Score;
        }

        private static double BerekenScoreMarketingTenOpzichteVanOmzet(RondeData data)
        {
            double minTarget = 0.0025;
            double maxTarget = 0.005;
            double marketingPercentage = (data.Supermarkt.MarketingBudget / 4) / data.Afgeleiden.OmzetPerKwartaal;
            double Score = 3 * Math.Clamp((marketingPercentage - minTarget)/(maxTarget - minTarget),0,1);
            return Score;
        }


        private static double BerekenWinstPercentageScore(RondeData data)
        {
            double minTarget = 0.1;
            double maxTarget = 0.2;
            double Score = 10 * Math.Clamp(((data.Afgeleiden.WinstPerKwartaal / data.Afgeleiden.OmzetPerKwartaal) - minTarget) / (maxTarget - minTarget), 0,1);
            return Score;
        }

        private static double BerekenScoreDerving(RondeData data)
        {
            double minTarget = 0.015;
            double maxTarget = 0.030;
            double Score = 5 * (1 - Math.Clamp((data.Supermarkt.DervingsPercentage/100.0 - minTarget) /(maxTarget- minTarget),0,1));
            return Score;
        }

        public static RondeScore TotaalRondeScore(RondeData data)
        {
            var Resultaat = new RondeScore();
            Resultaat.ScoreOmzetPerGewerktUur = BerekenScoreOmzetPerGewerktUur(data);
            Resultaat.ScoreOmzetPerOppervlakte = BerekenScoreOmzetPerOppervlakte(data);
            Resultaat.Efficiency = Resultaat.ScoreOmzetPerGewerktUur + Resultaat.ScoreOmzetPerOppervlakte;

            Resultaat.ScoreGeld = BerekenScoreGeld(data);
            Resultaat.ScoreSchuld = BerekenScoreSchuld(data);
            Resultaat.Financieel = Resultaat.ScoreGeld + Resultaat.ScoreSchuld;

            Resultaat.ScoreKlantenPerOppervlakte = BerekenScoreKlantenPerOppervlakte(data);
            Resultaat.ScoreKlanttevredenheid = BerekenScoreKlanttevredenheid(data);
            Resultaat.ScoreMarketingTenOpzichteVanOmzet = BerekenScoreMarketingTenOpzichteVanOmzet(data);
            Resultaat.KlantVriendelijkheid = Resultaat.ScoreKlantenPerOppervlakte + Resultaat.ScoreKlanttevredenheid + Resultaat.ScoreMarketingTenOpzichteVanOmzet;

            Resultaat.ScoreWinstPercentage = BerekenWinstPercentageScore(data);
            Resultaat.ScoreDerving = BerekenScoreDerving(data);
            Resultaat.Succes = Resultaat.ScoreWinstPercentage + Resultaat.ScoreDerving;

            Resultaat.Totaal = Resultaat.Efficiency + Resultaat.Financieel + Resultaat.KlantVriendelijkheid + Resultaat.Succes;
            return Resultaat;
        }
    }
}
