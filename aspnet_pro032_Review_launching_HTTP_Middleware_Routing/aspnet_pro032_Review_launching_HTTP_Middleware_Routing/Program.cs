namespace aspnet_pro032_Review_launching_HTTP_Middleware_Routing
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            app.Run(async(HttpContext context) =>
            {

                string path=context.Request.Path;
                await context.Response.WriteAsync(path);
            });
            app.Run();

        }

    }
}
