using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace AspNetFoaD2025.Models
{
    public class Livreur:UserColis
    {
        [MaxLength(20), Display(Name = "Matricule Livreur"), Required(ErrorMessage = "*")]
        public string Matricule { get; set; }

        [MaxLength(20), Display(Name = "Permi Livreur "), Required(ErrorMessage = "*")]
        public string Permi { get; set; }

        [MaxLength(25), Display(Name = "Carte Grise "), Required(ErrorMessage = "*")]
        public string CarteGrise { get; set; }

    }
}