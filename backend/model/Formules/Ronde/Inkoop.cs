namespace backend.model.Formules.Ronde
{
    public class Inkoop
    {
        private readonly int aantalInkoopproducten;
        private readonly double inkoopprijs;

        public Inkoop(int aantalInkoopproducten, double inkoopprijs)
        {
            this.aantalInkoopproducten = aantalInkoopproducten;
            this.inkoopprijs = inkoopprijs;
        }
        public int InkoopkostenScore()
        {
            double score = 7 * Math.Clamp(aantalInkoopproducten / 10.00, 0, 1);
            return (int)score;
        }
        public int InkoopprijsScore()
        {
            double score = 7 * Math.Clamp((inkoopprijs / 1.20), 0, 1);
            return (int)score;
        }
        public int InkoopScore()
        {
            return InkoopkostenScore() + InkoopprijsScore();
        }
    }
}
