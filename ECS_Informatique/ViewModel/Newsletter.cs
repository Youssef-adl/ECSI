using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ECS_Informatique.ViewModel
{
    public class Newsletter
    {
        /*********************[Primary Key]***********************/
        [Key]
        public int Id_Newsletter { get; set; }

       

        /*********************[Email]***********************/
        [Display(Name = "Email")]
        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "Le champ Email est obligatoire")]
        [EmailAddress(ErrorMessage = "Veuillez entrer une adresse email valide")]
        public string Email { get; set; }

        

        /*********************[Date Message]***********************/
        [Display(Name = "DateMessage")]
        [Column(TypeName = "datetime")]
        public DateTime Date_message { get; set; }
    }
}

