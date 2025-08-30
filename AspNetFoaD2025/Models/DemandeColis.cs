using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace AspNetFoaD2025.Models
{
    public class DemandeColis
    {
        [Key]
        public int IdDemandeColis  { get; set; }

        [Display(Name ="Client")]
        public int? IdClient { get; set; }
        [ForeignKey("IdClient")] public virtual Client Client { get; set; }


        [Display(Name = "Colis")]
        public int? IdColis { get; set; }
        [ForeignKey("IdColis")] public virtual Colis Colis { get; set; }


        [Display(Name ="livreur")]
        public int? IdLivreur { get; set; }
        [ForeignKey("IdLivreur")] public virtual Livreur Livreur { get; set; }


        [DataType(DataType.Date), Display(Name = "DateLivrer"), Required(ErrorMessage = "*")]
        public DateTime? DateLivrer { get; set; }


        [DataType(DataType.Date), Display(Name = "DateSouhaiter"), Required(ErrorMessage = "*")]
        public DateTime? DateSouhaite { get; set; }


        [DataType(DataType.Date), Display(Name = "DateDemande"), Required(ErrorMessage = "*")]
        public DateTime? DateDemande { get; set; }


        [MaxLength(10), Display(Name = "Statut"), Required(ErrorMessage = "*")]
        public string StatutDemande { get; set; }


        [MaxLength(25), Display(Name = "LieuDepart"), Required(ErrorMessage = "*")]
        public string lieuDepart { get; set; }


        [MaxLength(25), Display(Name = "LieuArrive"), Required(ErrorMessage = "*")]
        public string LieuArrive { get; set; }


        [ Display(Name = "Prix"), Required(ErrorMessage = "*")]
        public float Prix{ get; set; }


        [Display(Name = "lieu")]
        public int? IdLieu { get; set; }    
         [ForeignKey(" IdLieu ")] public virtual Lieu Lieu { get; set; }
    }
}