using System.ComponentModel.DataAnnotations;

namespace Clinique_VeterinaireApp.Models
{
    public class InventaireItem
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nom du produit")]
        public string Nom { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Quantité")]
        public int Quantite { get; set; }

        [Required]
        [Display(Name = "Type")]
        public string Type { get; set; } // Médicament / Matériel
    }
}
