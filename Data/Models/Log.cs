using System;

namespace Clinique_VeterinaireApp.Data.Models
{
    public class Log
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public string UserId { get; set; } // Id de l'utilisateur qui a fait l'action
        public string Action { get; set; } // Ex: "Création d'un rendez-vous"
        public string Details { get; set; } // Description détaillée
    }
}
