using System.ComponentModel.DataAnnotations;

namespace ECS_Informatique.ViewModel
{
    public class OfferWithCompetences
    {
        public int Id_offer { get; set; }

        [Display(Name = "Nom de poste")]
        [Required(ErrorMessage = "Le poste est obligatoire")]
        public string Nom_poste { get; set; }

        [Display(Name = "Description")]
        [Required(ErrorMessage = "Veuillez écrire un Description")]
        public string Description { get; set; }

        [Display(Name = "Diplome")]
        [Required(ErrorMessage = "Le Diplome est obligatoire")]
        public string Diplome { get; set; }

        [Display(Name = "Langue")]
        [Required(ErrorMessage = "La Langue est obligatoire")]
        public string Langue { get; set; }

        [Display(Name = "Experience")]
        [Required(ErrorMessage = "l'Experience est obligatoire")]
        public string Experience { get; set; }

        [Display(Name = "Type de contrat")]
        [Required(ErrorMessage = "Le type de contrat est obligatoire")]
        public string TypeContrat { get; set; }

        [Display(Name = "Mode de travail")]
        [Required(ErrorMessage = "Le mode de travail est obligatoire")]
        public string ModeTravail { get; set; }

        [Display(Name = "IsActive")]
        [Required(ErrorMessage = "Veuillez sélectionner un statut")]
        public string IsActive { get; set; }

        [Display(Name = "Date de soumission")]
        public DateTime Date_Poste { get; set; }

        // List of Competences for this offer
        public List<Competence> Competences { get; set; } = new List<Competence>();
    }
}
