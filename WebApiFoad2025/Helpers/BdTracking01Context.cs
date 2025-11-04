using Microsoft.EntityFrameworkCore;
using WebApiFoad2025.Entities;

namespace WebApiFoad2025.Helpers
{
    public class BdTracking01Context:DbContext
    {
        protected  readonly IConfiguration Configuration;
        public BdTracking01Context(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseNpgsql(Configuration.GetConnectionString("ConnBdTracking")); 
        }
        public DbSet<UserColis> UserColis { get; set; }

    }
}
