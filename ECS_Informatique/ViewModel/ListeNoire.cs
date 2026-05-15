using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ECS_Informatique.ViewModel
{
    public class ListeNoire
    {


        [Key]
        public int IdListeNoire { get; set; }

       
        [Column(TypeName = "varchar(50)")]
        public string IpAddress { get; set; }

        
        [Column(TypeName = "varchar(255)")]
        public string Raison { get; set; }  //= "Tentative répétée d'injection SQL";

        
        [Column(TypeName = "varchar(255)")]
        public string? EmailTente { get; set; } // Email utilisé lors de la tentative

        [Column(TypeName = "datetime")]
        public DateTime DateBan { get; set; }  //= DateTime.UtcNow;

        [Column(TypeName = "datetime")]
        public DateTime? DateExpirationBan { get; set; } // Null pour bannissement permanent

        [Column(TypeName = "varchar(200)")]
        public string TypeAttaque { get; set; }  //= "SQL Injection";

        [Column(TypeName = "varchar(200)")]
        public string? LocalisationMap { get; set; }

        public int NombreTentatives { get; set; }
        
    }
}
