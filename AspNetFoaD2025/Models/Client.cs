using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace AspNetFoaD2025.Models
{
    public class Client:UserColis
    {
        [MaxLength(10), Display(Name = "Code Client"), Required(ErrorMessage = "*")]
        public string CodeClient { get; set; }

       

        }
    
}