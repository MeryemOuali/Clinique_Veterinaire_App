using Clinique_VeterinaireApp.Data.Models;
using System.Collections.Generic;

namespace Clinique_VeterinaireApp.Models
{
    public class Proprietaire
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        // ⚡ C'est cette ligne qui est obligatoire pour EF Core
        public ICollection<Animal> Animaux { get; set; } = new List<Animal>();
        public string NomComplet => $"{Nom} {Prenom}";
    }
}
