using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AspNetFoaD2025.Models
{
    public class Lieu
    {
        [Key]
        public int IdLieu { get; set; }


        [Display(Name ="Codelieu"),Required(ErrorMessage ="*")]
        public string CodeLieu { get; set; }

       [MaxLength(50),Display(Name = " Libelle Lieu "), Required(ErrorMessage = "*")]
        public string LibelleLieu { get; set; }
    }
}