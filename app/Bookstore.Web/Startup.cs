using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using NLog;

namespace Bookstore.Web
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // Configure services here
        }

        public void Configure(IApplicationBuilder app, IHostEnvironment env)
        {
            LoggingSetup.ConfigureLogging();

            ConfigurationSetup.ConfigureConfiguration();

            DependencyInjectionSetup.ConfigureDependencyInjection(app);

            AuthenticationConfig.ConfigureAuthentication(app);
        }
    }

    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            // Configure logging here
            try
            {
                // Basic NLog setup
                LogManager.Setup().LoadConfiguration(builder => {
                    builder.ForLogger().FilterMinLevel(NLog.LogLevel.Info).WriteToConsole();
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring logging: {ex.Message}");
            }
        }
    }

    public static class ConfigurationSetup
    {
        public static void ConfigureConfiguration()
        {
            // Configure application configuration here
        }
    }

    public static class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IApplicationBuilder app)
        {
            // Configure dependency injection here
        }
    }

    public static class AuthenticationConfig
    {
        public static void ConfigureAuthentication(IApplicationBuilder app)
        {
            // Configure authentication here
        }
    }
}