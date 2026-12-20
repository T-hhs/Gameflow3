using System;
namespace backend.model.Formules.Ronde
{
    public class Financieel
    {
        private readonly int geld;
        private readonly int schuld;
        private readonly int winst;
        private readonly int dervingsPercentage;
        public Financieel(int geld, int schuld, int winst, int dervingsPercentage) 
        {
            this.geld = geld;
            this.schuld = schuld;
            this.winst = winst;
            this.dervingsPercentage = dervingsPercentage;
        }
        public int GeldScore()
        {
            double score = 7 * Math.Clamp(geld / 2500000, 0, 1);
            return (int)score;
        }
        public int SchuldScore()
        {
            double score = 5 * Math.Clamp(1 - schuld / 1000000, 0, 1);
            return (int)score;
        }
        public int WinstScore()
        {
            double score = 7 * Math.Clamp(winst / 200000, 0, 1);
            return (int)score;
        }
        public int DervingsScore() 
        {
            double score = 3 * Math.Clamp(geld / 100 * dervingsPercentage / 0.01 * geld, 0, 1);
            return (int)score;
        }
        public int FinancieelScore()
        {
            int score = GeldScore() + SchuldScore() + WinstScore() + DervingsScore();
            return score;
        }
    }
}