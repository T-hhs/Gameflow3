namespace backend.model.Formules.Ronde
{
    public class Verkoop
    {
        private readonly int voorraad;
        private readonly int dervingsPercentage;
        private readonly int huidigeOpslagOppervlakte;
        private readonly double verkoopprijs;

        public Verkoop(int voorraad, int dervingsPercentage, int huidigeOpslagOppervlakte, double verkoopprijs)
        {
            this.voorraad = voorraad;
            this.dervingsPercentage = dervingsPercentage;
            this.huidigeOpslagOppervlakte = huidigeOpslagOppervlakte;
            this.verkoopprijs = verkoopprijs;
        }
        public int VoorraadScore()
        {
            double score = 9 * Math.Clamp(voorraad - (voorraad / 100 * dervingsPercentage) / (0.9 * huidigeOpslagOppervlakte), 0, 1);
            return (int)score;
        }
        public int VerkoopprijsScore()
        {
            double score = 8 * Math.Clamp(verkoopprijs / 2.00, 0, 1);
            return (int)score;
        }
        public int VerkoopScore()
        {
            return VoorraadScore() + VerkoopprijsScore();
        }
    }
}
