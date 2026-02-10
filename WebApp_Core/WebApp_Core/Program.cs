namespace WebApp_Core
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //creating the web host and services
            var builder = WebApplication.CreateBuilder(args);

            //building the application
            var app = builder.Build();

            //setting up endpoints,routing and middleware component


            //app.MapGet("/", () => "Hello and welcome to ASP.Net Core!" + 

            //1 . System.Diagnostics.Process.GetCurrentProcess().ProcessName);

            //2.Read config info
            string? OurKeyvalue = builder.Configuration.GetValue<string>("OurNewKey","default");
            //get the configuration value 
            string? keyval = builder.Configuration["OurNewKey"];

            app.MapGet("/", () => $"{keyval}");


            app.Run();//without this the code will not run


        }
    }
}
