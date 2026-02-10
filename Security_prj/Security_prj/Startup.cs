using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Security_prj.Startup))]
namespace Security_prj
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
