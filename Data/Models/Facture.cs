namespace Clinique_VeterinaireApp.Data.Models
{
    public class Facture
    {
        public int Id { get; set; }
        public string ClientId { get; set; }
        public ApplicationUser Client { get; set; }
        public DateTime Date { get; set; }
        public decimal Montant { get; set; }
        public string Description { get; set; }

        // Nouveaux champs ajoutés
        public bool EstPaye { get; set; }
        public DateTime? DatePaiement { get; set; }
        public string ModePaiement { get; set; }
    }
}
