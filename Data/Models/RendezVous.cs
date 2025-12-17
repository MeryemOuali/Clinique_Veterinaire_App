using Clinique_VeterinaireApp.Models;
using System;
using System.ComponentModel.DataAnnotations;

namespace Clinique_VeterinaireApp.Data.Models
{
    public class RendezVous
    {
        public int Id { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime Date { get; set; }

        // 🔹 Animal concerné
        [Required]
        public int AnimalId { get; set; }
        public Animal Animal { get; set; }

        // 🔹 Réceptionniste (créateur)
        public string ReceptionnisteId { get; set; }
        public ApplicationUser Receptionniste { get; set; }

        // 🔹 Vétérinaire affecté
        public string VeterinaireId { get; set; }
        public ApplicationUser Veterinaire { get; set; }

        // 🔹 Statut du rendez-vous
        [Required]
        public string Statut { get; set; } = "En attente";
        // En attente | Confirmé | Annulé | Terminé
    }
}
