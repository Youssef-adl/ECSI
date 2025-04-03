namespace ECS_Informatique.ViewModel
{
    public class OfferFilterViewModel
    {
        public int? YearFilter { get; set; }
        public string StatusFilter { get; set; } // "Oui" or "Non"
        public List<Offer> Offers { get; set; }
    }
}
