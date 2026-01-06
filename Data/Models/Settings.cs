using System.ComponentModel.DataAnnotations;

    namespace Clinique_VeterinaireApp.Data.Models
    {
        public class Setting
        {
            public int Id { get; set; }

            [Required]
            public string Key { get; set; }  // Nom du paramètre, ex: "DefaultAppointmentDuration"

            [Required]
            public string Value { get; set; } // Valeur du paramètre, ex: "30" (minutes)
        }
    }


