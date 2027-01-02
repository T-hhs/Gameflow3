namespace backend.model.Formules
{
    public class RondeData
    {
        public SupermarktAfgeleiden Afgeleiden { get; private set; }
        public SupermarktParameters Supermarkt { get; private set; }
        public MarktSegmentData MarktSegment { get; private set; }

        public RondeData(SupermarktParameters superMarkt, MarktSegmentData marktSegment)
        {
            Supermarkt = superMarkt;
            MarktSegment = marktSegment;
            Afgeleiden = new SupermarktAfgeleiden(superMarkt, marktSegment);
        }  
    }
}