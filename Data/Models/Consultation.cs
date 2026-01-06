using System;
using Clinique_VeterinaireApp.Models;

namespace Clinique_VeterinaireApp.Data.Models
{
    public class Consultation
    {
        public int Id { get; set; }

        public int AnimalId { get; set; }
        public Animal? Animal { get; set; }     

        public DateTime DateConsultation { get; set; }
        public string Diagnostic { get; set; }
        public string Traitement { get; set; }

        public string? AssistantId { get; set; }
        public ApplicationUser? Assistant { get; set; }  
    }
}
