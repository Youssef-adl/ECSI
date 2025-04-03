using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace ECS_Informatique.ViewModel
{
    public class Offer
    {
        [Key]
        public int Id_offer { get; set; }

        [Display(Name = "Nom de poste")]
        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "Le poste est obligatoire")]
        public string Nom_poste { get; set; }

        [Display(Name = "Description")]
        [Column(TypeName = "text")]
        [Required(ErrorMessage = "Veuillez écrire un Description")]
        public string Description { get; set; }

        [Display(Name = "Diplome")]
        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "Le Diplome est obligatoire")]
        public string Diplome { get; set; }

        [Display(Name = "Langue")]
        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "La Langue est obligatoire")]
        public string Langue { get; set; }

        [Display(Name = "Experience")]
        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "l'Experience est obligatoire")]
        public string Experience { get; set; }

      

        [Display(Name = "Type de contrat")]
        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "Le type de contrat est obligatoire")]
        public string TypeContrat { get; set; }

        [Display(Name = "Mode de travail")]
        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "Le mode de travail est obligatoire")]
        public string ModeTravail { get; set; }

        [Display(Name = "IsActive")]
        [Column(TypeName = "varchar(10)")]
        [Required(ErrorMessage = "Veuillez sélectionner un statut")]
        public string IsActive { get; set; } // "Oui" or "Non"



        [Display(Name = "Date de soumission")]
        [Column(TypeName = "datetime")]
        public DateTime Date_Poste { get; set; }

        
    }
}
