using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(AspNetFoaD2025.Startup))]
namespace AspNetFoaD2025
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
