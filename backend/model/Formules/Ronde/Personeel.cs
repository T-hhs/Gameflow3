namespace backend.model.Formules.Ronde
{
    public class Personeel
    {
        private readonly int personeelsinvestering;
        private readonly int aantalPersoneel;
        private readonly double verkoopprijs;
        private readonly int aantalVerkochteProducten;
        private readonly int trainingsInvestering;

        public Personeel(int personeelsinvestering, int aantalPersoneel, double verkoopprijs, int aantalVerkochteProducten, int trainingsInvestering)
        {
            this.aantalPersoneel = aantalPersoneel;
            this.personeelsinvestering = personeelsinvestering;
            this.verkoopprijs = verkoopprijs;
            this.aantalVerkochteProducten = aantalVerkochteProducten;
            this.trainingsInvestering = trainingsInvestering;
        }
        public int PersoneelskostenScore()
        {
            double score = 7 * Math.Clamp((personeelsinvestering / aantalPersoneel) / (0.14 * verkoopprijs * aantalVerkochteProducten), 0, 1);
            return (int)score;
        }
        public int PersoneelskwaliteitScore()
        {
            double score = 8 * Math.Clamp((trainingsInvestering / aantalPersoneel) / 250, 0, 1); 
            return (int)score;
        }
        public int PersoneelScore()
        {
            return PersoneelskostenScore() + PersoneelskwaliteitScore();
        }
    }
}
