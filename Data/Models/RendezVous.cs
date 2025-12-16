using System;
using Clinique_VeterinaireApp.Models;

namespace Clinique_VeterinaireApp.Data.Models
{
    public class RendezVous
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }

        public int AnimalId { get; set; }
        public Animal Animal { get; set; }

        public string ReceptionnisteId { get; set; }
        public ApplicationUser Receptionniste { get; set; }
    }
}
