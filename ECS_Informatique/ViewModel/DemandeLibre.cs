using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECS_Informatique.ViewModel
{
    public class DemandeLibre
    {
        [Key]
        public int Id_demandeLibre { get; set; }

        [Display(Name = "Nom et Prénom")]
        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "Le champ Nom et Prénom est obligatoire")]
        public string Name { get; set; }

        [Display(Name = "Email")]
        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "Le champ Email est obligatoire")]
        [EmailAddress(ErrorMessage = "Veuillez entrer une adresse email valide")]
        public string Email { get; set; }

        [Display(Name = "Téléphone")]
        [Column(TypeName = "varchar(20)")]
        [Required(ErrorMessage = "Le champ Téléphone est obligatoire")]
        public string Phone { get; set; }

        [Display(Name = "Type de demande")]
        [Column(TypeName = "varchar(10)")]
        [Required(ErrorMessage = "Veuillez sélectionner un type de demande")]
        public string JobType { get; set; } // "stage" or "emploi"

        [Display(Name = "Poste recherché")]
        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "Veuillez spécifier le poste recherché")]
        public string Poste { get; set; }

        [Display(Name = "Chemin du CV")]
        [Column(TypeName = "varchar(500)")]
        public string? CVPath { get; set; }

        [NotMapped] // This property won't be mapped to the database
        [Display(Name = "CV")]
        [Required(ErrorMessage = "Veuillez téléverser un CV")]
        public IFormFile CV { get; set; }

        [Display(Name = "Lettre de motivation")]
        [Column(TypeName = "text")]
        [Required(ErrorMessage = "Veuillez écrire une lettre de motivation")]
        public string Message { get; set; }

        [Display(Name = "Date de soumission")]
        [Column(TypeName = "datetime")]
        public DateTime Date_demande { get; set; }
    }
}