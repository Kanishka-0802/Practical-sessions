using Microsoft.Extensions.FileProviders;
using System.Threading.Tasks;

namespace DefaultPage_Prj
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();


            //setting default files options to customize nstartup html file 
            //DefaultFilesOptions defaultFilesOptions = new DefaultFilesOptions();    

            ////clear any default names if exists

            //defaultFilesOptions.DefaultFileNames.Clear();

            ////add our default file to the options 
            //defaultFilesOptions.DefaultFileNames.Add("Custom.Html");


            ////now set the options to the middleware  

            //app.UseDirectoryBrowser();//display the directory  of htmlpages(details modified,size) and provide link

            //app.UseDefaultFiles(defaultFilesOptions);
            //app.UseStaticFiles();


            //3.fileserver middleware which encompasses all the above 3 middleware

            //var fileserveroptions = new FileServerOptions
            //{
            //    EnableDirectoryBrowsing = true,
            //    FileProvider = new PhysicalFileProvider
            //    (Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"))
            //};
            //fileserveroptions.DefaultFilesOptions.DefaultFileNames.Clear();
            // app.UseFileServer(fileserveroptions);



            //app.MapGet("/", () => "Hello World!");


            //4.Developmentexception page
            if (app.Environment.IsDevelopment()){
                app.UseDeveloperExceptionPage();
            }
          
            app.MapGet("/", async context =>
            {
                int num1 = 10,num2 = 5;
                int res = num1 / num2;
                await context.Response.WriteAsync($"Result : {res}");
            });

            //app.Run(async(context)=>{
            //    await context.Response.WriteAsync("Handled request and reponding...");
            //});


            app.Run();
        }
    }
}
