using Microsoft.AspNetCore.Identity;
using System;
using Clinique_VeterinaireApp.Models;

namespace Clinique_VeterinaireApp.Data.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Nom { get; set; }
        public string Prenom { get; set; }

        public ICollection<Animal> Animaux { get; set; }
    }
}