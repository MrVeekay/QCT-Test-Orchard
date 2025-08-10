
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using System.Data.Entity;
using Newtonsoft.Json;

namespace Bookstore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add configuration sources
            builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddEnvironmentVariables();

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Add database connection string
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                // Fallback to the connection string from Web.config if not in appsettings.json
                connectionString = "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";
                // Add the connection string to the configuration
                builder.Services.AddSingleton<IConfiguration>(config =>
                {
                    var configBuilder = new ConfigurationBuilder()
                        .AddConfiguration(builder.Configuration)
                        .AddInMemoryCollection(new Dictionary<string, string>
                        {
                            { "ConnectionStrings:BookstoreDatabaseConnection", connectionString }
                        });
                    return configBuilder.Build();
                });
            }

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews()
                .AddNewtonsoftJson(options =>
                {
                    // Configure Newtonsoft.Json settings if needed
                });

            // Register areas
            builder.Services.AddMvc()
                .AddMvcOptions(options => {
                    // Add any global filters here if needed
                    options.EnableEndpointRouting = true;
                    // Client validation is enabled by default in Core
                });

            // Configure logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            // Add application settings from Web.config
            builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

            var app = builder.Build();

            // Configure the HTTP request pipeline (formerly Configure method)
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            // Configure bundling and minification if needed
            // app.UseWebOptimizer();

            app.UseRouting();

            app.UseAuthorization();

            // Register routes (equivalent to RouteConfig.RegisterRoutes)
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Register area routes if needed
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            // Set environment from configuration if needed
            var environment = app.Configuration["AppSettings:Environment"] ?? "Development";
            var servicesConfig = new Dictionary<string, string>
            {
                { "Authentication", app.Configuration["AppSettings:Services/Authentication"] ?? "local" },
                { "Database", app.Configuration["AppSettings:Services/Database"] ?? "local" },
                { "FileService", app.Configuration["AppSettings:Services/FileService"] ?? "local" },
                { "ImageValidationService", app.Configuration["AppSettings:Services/ImageValidationService"] ?? "local" },
                { "LoggingService", app.Configuration["AppSettings:Services/LoggingService"] ?? "local" }
            };

            // Global error handling
            app.Use(async (context, next) =>
            {
                try
                {
                    await next(context);
                }
                catch (Exception ex)
                {
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An unhandled exception occurred");
                    throw;
                }
            });

            app.Run();
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }

    public class AppSettings
    {
        public string Environment { get; set; } = "Development";

        // Services configuration
        public string ServicesAuthentication { get; set; } = "local";
        public string ServicesDatabase { get; set; } = "local";
        public string ServicesFileService { get; set; } = "local";
        public string ServicesImageValidationService { get; set; } = "local";
        public string ServicesLoggingService { get; set; } = "local";

        // Authentication settings
        public string AuthenticationCognitoLocalClientId { get; set; }
        public string AuthenticationCognitoAppRunnerClientId { get; set; }
        public string AuthenticationCognitoMetadataAddress { get; set; }
        public string AuthenticationCognitoCognitoDomain { get; set; }

        // File service settings
        public string FilesBucketName { get; set; }
        public string FilesCloudFrontDomain { get; set; }

        // Client validation settings
        public bool ClientValidationEnabled { get; set; } = true;
    }
}