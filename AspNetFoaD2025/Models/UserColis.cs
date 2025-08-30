using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace AspNetFoaD2025.Models
{
    public class UserColis
    {
        [Key]
        public int IdUserColis { get; set; }

       [MaxLength(80),Display(Name ="Nom"),Required(ErrorMessage ="*")]
        public string NomUserColis { get; set; }
        [MaxLength(80), Display(Name = "Prenom"), Required(ErrorMessage = "*")]
        public string PrenomUserColis { get; set; }

        [MaxLength(80), Display(Name = "Email"), Required(ErrorMessage = "*")]
        public string EmailUserColis { get; set; }

        [MaxLength(150), Display(Name = "Adresse"), Required(ErrorMessage = "*")]
        public string AdresseUserColis { get; set; }

        [MaxLength(10), Display(Name = "Statut"), Required(ErrorMessage = "*")]
        public string StatutUserColis { get; set; }

        [MaxLength(20), Display(Name = "CNI"), Required(ErrorMessage = "*")]
        public string CniUserColis {  get; set; }

        [MaxLength(15), Display(Name = "Telephone"), Required(ErrorMessage = "*")]
        public string TelUserColis { get; set; }
        
    }
}