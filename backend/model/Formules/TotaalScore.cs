namespace backend.model.Formules
{
    public class TotaalScore
    {
        private readonly int doelScore; 
        private readonly int rondeScore;
        public TotaalScore() 
        {
            this.doelScore = 0;
            this.rondeScore = 0;
        }
        public int ScoreTotaal()
        {
            return (int)(0.3 * doelScore + 0.7 * rondeScore);
        }
    }
}
