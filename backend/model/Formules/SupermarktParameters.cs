using Microsoft.AspNetCore.Mvc;

namespace backend.model.Formules
{
    public enum MarktSegmentEnum
    {
        ServiceSupermarkt, HardDiscount, SoftDiscount, Premium
    }
    public class SupermarktParameters
    {
        public double Geld {  get; set; }
        public double Schuld { get; set; }
        public double WinkelOppervlakte { get; set; }
        public double VulGraad { get; set; }
        public int AantalPersoneel { get; set; }
        public double KlantTevredenheid {  get; set; }
        public MarktSegmentEnum MarktSegment {  get; set; }
        public double DervingsPercentage {  get; set; }
        public double MarketingBudget { get; set; }
    }
}
