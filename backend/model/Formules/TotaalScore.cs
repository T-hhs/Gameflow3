namespace backend.model.Formules
{
    public class TotaalScore
    {
        public static double ScoreTotaal(RondeData huidige, RondeData? vorige)
        {
            return (RondeScore.TotaalRondeScore(huidige).Totaal + DoelenScore.TotaalDoelenScore(huidige, vorige).DoelScore);
        }
    }
}
