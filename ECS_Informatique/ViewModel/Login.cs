using System.ComponentModel.DataAnnotations;

namespace ECS_Informatique.ViewModel
{
    public class Login
    {
       
            [Required]
            [Display(Name = "Email")]
            public string Email { get; set; }

            [Required]
            [Display(Name = "Password")]
            public string Password { get; set; }
        
    }
}
