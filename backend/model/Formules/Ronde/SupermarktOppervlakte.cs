using System;
namespace backend.model.Formules.Ronde
{
    public class SupermarktOppervlakte
    {
        private readonly int huidigeWinkelOppervlakte;
        private readonly int aantalPersoneel;
        private readonly int huidigeOpslagOppervlakte;

        public SupermarktOppervlakte(int huidigeWinkelOppervlakte, int aantalPersoneel, int huidigeOpslagOppervlakte)
        {
            this.huidigeWinkelOppervlakte = huidigeWinkelOppervlakte;
            this.aantalPersoneel = aantalPersoneel;
            this.huidigeOpslagOppervlakte = huidigeOpslagOppervlakte;
        }
        public int WinkelOppervlakteScore()
        {
            double score = 7 * Math.Clamp((huidigeWinkelOppervlakte / aantalPersoneel) / 95, 0, 1);
            return (int)score;
        }
        public int OpslagOppervlakteScore()
        {
            double score = 5 * Math.Clamp((huidigeOpslagOppervlakte / aantalPersoneel) / 95, 0, 1);
            return (int)score;
        }
        public int SupermarktOppervlakteScore()
        {
            return WinkelOppervlakteScore() + OpslagOppervlakteScore();
        }
    }
}
