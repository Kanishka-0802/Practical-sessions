using System.Runtime.CompilerServices;

namespace MiddleWare
{
    public class Program
    {
        public static void Main(string[] args)
        {

            // to use custom webroot name,we have to use the applications options
            WebApplicationOptions options = new WebApplicationOptions()
            {
                 WebRootPath ="MyWebRoot",
                 Args=args,
                 EnvironmentName ="Production",
            };
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            //app.UseStaticFiles();
            

            //app.MapGet("/", () => "Hello World!");

            //-----------1. understanding route patterns

            //app.MapGet("/greet", () => "Hello from /greet endpoint");

            //app.MapGet("/greet/{name}",(string name)=>$"Welcome , {name}");

            //----------2.configure middleware and execute using run 


            //app.Run(async (context) =>
            //{
            //    await context.Response.WriteAsync("Getting Response from First Middleware");
            //});

            //--------3.calling a separate defined middleware
            //app.Run(FirstMiddleware);




            //----------4.second run middleware
            //app.Run(async (context) =>
            //{
            //    await context.Response.WriteAsync("Getting Response from First Middleware");
            //});
            //app.Run();

            //app.Run(async (context) =>
            //{
            //    await context.Response.WriteAsync("Getting Response from Second Middleware");
            //});


            //---------5.to apply use() extension to solve 

            //app.Use(async (context, next) =>
            //{
            //    await context.Response.WriteAsync("Started First Middleware .." + "<br>");
            //    await next();
            //});


            //app.Run(async (context) =>
            //{
            //    await context.Response.WriteAsync("Started Second Middleware .." + "<br>");

            //});

            //6.configuring chain of  middlewares and calling with use extension

            //app.Use(async (context, next) =>
            //{
            //    await context.Response.WriteAsync("Response from 1st Middleware");
            //    await next();
            //});

            //app.Run(async (context) =>
            //{
            //    await context.Response.WriteAsync("Response from 2nd  Middleware");

            //});



            //app.Run(async (context) =>
            //{
            //    await context.Response.WriteAsync("Response from 3rd  Middleware");

            //});



            //----------7



            app.MapGet("/", () => $"EnvironmentName{app.Environment.EnvironmentName} \n  " +
            $"ApplicationName : {app.Environment.ApplicationName} \n  "+
            $"WebRootPath     : {app.Environment.WebRootPath} \n" +
            $"ContentRootPath : {app.Environment.ContentRootPath}"
            );




            app.Run();
        }

        //private static async Task FirstMiddleware(HttpContext context)
        //{
        //    await context.Response.WriteAsync("Getting  Response from First Middleware");
        //}





       
        




    }
}

