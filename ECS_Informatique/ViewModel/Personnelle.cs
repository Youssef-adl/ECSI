using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ECS_Informatique.ViewModel
{
    public class Personnelle
    {
        /*********************[Primary Key]***********************/
        [Key]
        public int Id_perso { get; set; }

        /*********************[Nom Complet]***********************/
        [Display(Name = "NomComplet")]
        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "Le champ Nom complet est obligatoire")]
        public string Nom_complet { get; set; }

        /*********************[Email]***********************/
        [Display(Name = "Email")]
        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "l'Email est obligatoire")]
        public string Email { get; set; }


        /*********************[Password ]***********************/
        [Display(Name = "Password")]
        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "Le Mot de passe est obligatoire")]
        public string Password { get; set; }

        /*********************[Role]***********************/
        [Display(Name = "Role")]
        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "Le Role est obligatoire")]
        public string Role { get; set; }

        /*********************[IsActif]***********************/
        [Display(Name = "IsActif")]
        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "IsActif est obligatoire")]
        public string IsActif { get; set; }
    }
}
