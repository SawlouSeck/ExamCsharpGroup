using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace AspNetFoaD2025.Models
{
    public class Colis
    {
        [Key]
        public int IdColis { get; set; }

        [ MaxLength(80), Display(Name = "Libelle Colis"), Required(ErrorMessage ="*")]
        public string LibelleColis {  get; set; }


        [MaxLength(1000), Display(Name ="Description Colis"), Required(ErrorMessage ="*")]
       public string DescriptionColis { get; set; }

        [Display(Name ="Poids Colis"), Required(ErrorMessage ="*")]
        public float PoidsColis { get; set; }


        [Display(Name =" Code Colis ") , Required(ErrorMessage ="*")]
        public string CodeColis { get; set; }

        [MaxLength(20),Display(Name = " Type Colis "), Required(ErrorMessage = "*")]
        public string TypeColis { get; set; }

    }
}