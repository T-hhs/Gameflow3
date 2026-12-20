using System;
namespace backend.model.Formules.Doel
{
    public class DoelenFormules
    {
        private readonly int tevredenheid = 0;
        private readonly int omzet = 0;
        private readonly int aantalKlanten = 0;
        private readonly int totaalGeld = 0;
        private readonly int bezettingsbalans = 0;
        private readonly int betrouwbaarheid = 0;

        public DoelenFormules(String [] GekozenDoelen)
        {
            foreach (String GekozenDoel in GekozenDoelen)
            {
                switch (GekozenDoel)
                {
                    case "Tevredenheid": tevredenheid = 1;
                        break;
                    case "Omzet": omzet = 1;
                        break;
                    case "aantalKlanten":
                        aantalKlanten = 1;
                        break;
                    case "totaalGeld":
                        totaalGeld = 1;
                        break;
                    case "bezettingsbalans":
                        bezettingsbalans = 1;
                        break;
                    case "betrouwbaarheid":
                        betrouwbaarheid = 1;
                        break;
                }
            }
        }
        public int Tevredenheid(int tevredenheid, int personeelsInvestering, int aantalPersoneel, double verkoopPrijs, int aantalVerkochteProducten, int huidigeWinkelOppervlakte, int aantalKlanten)
        {
            double score = (100 / 3) * Math.Clamp(Math.Clamp(tevredenheid / 100, 0, 1) + Math.Clamp((personeelsInvestering / aantalPersoneel) / (0.14 * verkoopPrijs * aantalVerkochteProducten), 0, 1) + (Math.Clamp(((huidigeWinkelOppervlakte / aantalKlanten) / 15), 0, 1)) / 3, 0, 1);
            return (int)score;
        }

        public int Omzet(double VerkoopPrijs, int aantalVerkochteProducten, double dervingingsFactor, int personeelsInvestering, int aantalPersoneel, double vasteLasten)
        {
            double score = (100 / 3) * (Math.Clamp(VerkoopPrijs * aantalVerkochteProducten - (((VerkoopPrijs * aantalVerkochteProducten) / 100 * dervingingsFactor) + (personeelsInvestering / aantalPersoneel) + vasteLasten) / 100000, 0, 1));
            return (int)score;
        }

        public int AantalKlanten(int tevredenheid, int huidigeWinkelOppervlakte, int winkelOppervlakte)
        {
            double score = (100 / 3) * Math.Clamp(tevredenheid * huidigeWinkelOppervlakte / winkelOppervlakte, 0, 1);
            return (int)score;
        }

        public int TotaalGeld(int Geld)
        {
            double score = (100 / 3) * Math.Clamp(Geld / 10000000, 0, 1);
            return (int)score;
        }

        public int Bezettingsbalans(int huidigeWinkelOppervlakte, int aantalPersoneel, int huidigeOpslagOppervlakte)
        {
            double score = (100 / 3) * (4 * (Math.Clamp((huidigeWinkelOppervlakte / aantalPersoneel) / 95, 0, 1)) / 3 + Math.Clamp((huidigeOpslagOppervlakte / aantalPersoneel) / 95, 0, 1) / 2);
            return (int)score;
        }

        public int Betrouwbaarheid(int nieuweRondeScore, int vorigeRondeScore)
        {
            double score = (100 / 3) * (1 - Math.Clamp(Math.Abs(nieuweRondeScore - vorigeRondeScore / vorigeRondeScore), 0, 1));
            return (int)score;
        }

        public int DoelScore()
        {
            var doelScore = tevredenheid * Tevredenheid() + omzet * Omzet() + aantalKlanten * AantalKlanten() + totaalGeld * TotaalGeld() 
                            + bezettingsbalans * Bezettingsbalans() + betrouwbaarheid * Betrouwbaarheid();
            return doelScore;
        }
    }
}