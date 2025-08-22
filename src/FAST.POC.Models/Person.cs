namespace FAST.POC.Models
{
    public class Person
    {
        public Guid Id { get; set; }

        public string Firstname { get; set; } = "";
        public string Lastname { get; set; } = "";

        public DateTime? BirthDate { get; set; }

        public int NbCommands { get; set; }

        public string Email { get; set; } = "";

        public string PhoneNumber { get; set; } = "";

        public string Password { get; set; } = "";

        public bool PremiumUser { get; set; }

        public SubscriptionPlans SubscriptionPlan { get; set; } = SubscriptionPlans.Gratuit;

        public List<Fruits> FavoriteFruits { get; set; } = [];

        public Vegetables? FavoriteVegetable { get; set; }

        public int FavoriteTemperature { get; set; }

        public int ClientEvaluation { get; set; }
    }
}
