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

        // ⚡ C'est cette ligne qui est obligatoire pour EF Core
        public ICollection<Animal> Animaux { get; set; } = new List<Animal>();
    }
}
