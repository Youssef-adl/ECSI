using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ECS_Informatique.ViewModel
{
    public class Competence
    {
        [Key]
        public int Id_Competence { get; set; }
        public int Id_offer { get; set; }

        [Display(Name = "Compétence")]
        [Column(TypeName = "text")]
        [Required(ErrorMessage = "Veuillez écrire des compétences")]
        public string Competencee { get; set; }
    }
}
