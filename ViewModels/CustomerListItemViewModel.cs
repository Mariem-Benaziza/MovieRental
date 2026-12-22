namespace MovieRental.ViewModels
{
    // TP3 : projection (Select) -> ne charge que les colonnes utiles à la liste
    public class CustomerListItemViewModel
    {
        public string Name { get; set; } = "";
        public string? Email { get; set; }
        public string MembershipName { get; set; } = "";
        public int DiscountPercent { get; set; }
    }
}
