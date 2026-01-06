using System;
using System.ComponentModel.DataAnnotations;

namespace Clinique_VeterinaireApp.Data.Models
{
    public class RendezVous
    {
        public int Id { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public int AnimalId { get; set; }
        public Animal? Animal { get; set; }

        // 🔹 Clé étrangère vers ApplicationUser (Id est string)
        [Required]
        public string VeterinaireId { get; set; }
        public ApplicationUser? Veterinaire { get; set; }

        
        public string? ReceptionnisteId { get; set; }
        public ApplicationUser? Receptionniste { get; set; }

        [Required]
        public string Statut { get; set; } = "En attente";
    }
}
