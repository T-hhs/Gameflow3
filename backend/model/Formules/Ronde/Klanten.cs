namespace backend.model.Formules.Ronde
{
    public class Klanten
    {
        private readonly int tevredenheid;
        private readonly int promotiebesteding;
        private readonly int winst;

        public Klanten(int tevredenheid, int promotiebesteding, int winst)
        {
            this.tevredenheid = tevredenheid;
            this.promotiebesteding = promotiebesteding;
            this.winst = winst;
        }
        public int KlanttevredenheidsScore()
        {
            double score = 15 * Math.Clamp(tevredenheid / 100, 0, 1);
            return (int)score;
        }
        public int PromotieScore()
        {
            double score = 5 * Math.Clamp(promotiebesteding / 0.01 * winst, 0, 1);
            return (int)score;
        }
        public int KlantenScore()
        {
            return KlanttevredenheidsScore() + PromotieScore();
        }
    }
}
