using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ECS_Informatique.ViewModel
{
    public class Contact
    {
        /*********************[Primary Key]***********************/
        [Key]
        public int Id_contact { get; set; }

        /*********************[Nom Complet]***********************/
        [Display(Name = "NomComplet")]
        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "Le champ Nom complet est obligatoire")]
        public string Nom_complet { get; set; } 

        /*********************[Email]***********************/
        [Display(Name = "Email")]
        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "Le champ Email est obligatoire")]
        [EmailAddress(ErrorMessage = "Veuillez entrer une adresse email valide")]
        public string Email { get; set; } 

        /*********************[Téléphone]***********************/
        [Display(Name = "Téléphone")]
        [Column(TypeName = "varchar(20)")]
        [Phone(ErrorMessage = "Veuillez entrer un numéro de téléphone valide")]
        public string? Telephone { get; set; }

        /*********************[Objet]***********************/
        [Display(Name = "Objet")]
        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "Le champ Objet est obligatoire")]
        public string Objet { get; set; }

        /*********************[Message]***********************/
        [DataType(DataType.MultilineText)]
        [Display(Name = "Message")]
        [Column(TypeName = "varchar(5000)")]  // Using text type for longer messages
        [Required(ErrorMessage = "Le champ Message est obligatoire")]
        public string Message { get; set; }

        /*********************[Date Message]***********************/
        [Display(Name = "DateMessage")]
        [Column(TypeName = "datetime")]
        public DateTime Date_message { get; set; } 
    }
}
