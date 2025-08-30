using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace AspNetFoaD2025.Models
{
    public class BdTrakingContext: DbContext
    {
        public BdTrakingContext() :base("connBdTraking")
        {
        }
        public DbSet<Colis> Colis { get; set; }
        public  DbSet<Client> Clients { get; set; }

        public DbSet<Admin> Admins { get; set; }

        public DbSet<DemandeColis> DemandeColis { get;set; }

        public DbSet<Livreur> Livreurs { get;set; } 

        public DbSet<SuiviDemande> SuiviDemandes { get; set; }

        public DbSet<UserColis> UserColis { get; set; }

    }
}