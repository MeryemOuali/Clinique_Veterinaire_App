using Clinique_VeterinaireApp.Models;
using System.ComponentModel.DataAnnotations;

public class Animal
{
    public int Id { get; set; }

    [Required]
    public string Nom { get; set; }

    [Required]
    public string Espece { get; set; }

    public string Race { get; set; }

    [DataType(DataType.Date)]
    public DateTime DateNaissance { get; set; }

    // Clé étrangère vers le propriétaire
    public int ProprietaireId { get; set; }
    public Proprietaire Proprietaire { get; set; }
}
