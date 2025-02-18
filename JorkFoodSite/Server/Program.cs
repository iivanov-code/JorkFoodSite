using JorkFoodSite.Server;
using Microsoft.AspNetCore;

namespace JorkFoodSite
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            BuildWindowsServiceHost(args).Run();
        }

        private static IHost BuildWindowsServiceHost(string[] args)
        {
            return Host.CreateDefaultBuilder(args)
                       .ConfigureWebHostDefaults(webBuilder =>
                       {
                           webBuilder.BuildWebHost();
                       }).UseWindowsService().Build();
        }

        public static IWebHost BuildWebHost(string[] args)
        {
            IWebHost host = WebHost.CreateDefaultBuilder(args)
              .BuildWebHost().Build();

            return host;
        }

        private static IWebHostBuilder BuildWebHost(this IWebHostBuilder webHost)
        {
            string basePath = PathUtils.GetBasePath(typeof(Program));

            return webHost.UseContentRoot(basePath)
               .ConfigureAppConfiguration((context, builder) =>
               {
                   builder.SetBasePath(basePath);

                   builder.LoadAppSettings(context.HostingEnvironment.EnvironmentName, basePath);
               }).UseStartup<Startup>();
        }

        private static void LoadAppSettings(this IConfigurationBuilder builder, string environment, string location)
        {
            builder.AddJsonFile(Path.Combine(location, "appsettings.json"), true);
            builder.AddJsonFile(Path.Combine(location, $"appsettings.{environment}.json"), true);
        }
    }
}
