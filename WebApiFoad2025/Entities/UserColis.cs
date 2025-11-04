using System.ComponentModel.DataAnnotations;

namespace WebApiFoad2025.Entities
{
    public class UserColis
    {
        [Key]
        public int IdUserColis { get; set; }

        [MaxLength(80),Required(ErrorMessage = "*")]
        public string NomUserColis { get; set; }
        [MaxLength(80),Required(ErrorMessage = "*")]
        public string PrenomUserColis { get; set; }

        [MaxLength(80), Required(ErrorMessage = "*")]
        public string EmailUserColis { get; set; }

        [MaxLength(150), Required(ErrorMessage = "*")]
        public string AdresseUserColis { get; set; }

        [MaxLength(10), Required(ErrorMessage = "*")]
        public string StatutUserColis { get; set; }

        [MaxLength(20), Required(ErrorMessage = "*")]
        public string CniUserColis { get; set; }

        [MaxLength(15), Required(ErrorMessage = "*")]
        public string TelUserColis { get; set; }
    }
}
