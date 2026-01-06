using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Animal
{
    public int Id { get; set; }

    [Required]
    public string Nom { get; set; }

    [Required]
    public string Espece { get; set; }

    public string Race { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime DateNaissance { get; set; }

    // Clé étrangère (OBLIGATOIRE)
    [Required]
    public int ProprietaireId { get; set; }

    // Navigation (NON requise dans le formulaire)
    [ValidateNever]
    public Proprietaire Proprietaire { get; set; }
}