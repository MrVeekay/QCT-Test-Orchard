using System;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using Bookstore.Domain.Customers;
using Microsoft.AspNetCore.Http;
using Microsoft.Owin;
using Microsoft.AspNetCore.Builder;
using HttpContextCore = Microsoft.AspNetCore.Http.HttpContext;
using HttpContextWeb = System.Web.HttpContext;

namespace Bookstore.Web.Helpers
{
    public class LocalAuthenticationMiddleware
    {
        private const string UserId = "FB6135C7-1464-4A72-B74E-4B63D343DD09";
        private readonly RequestDelegate _next;
        private readonly ICustomerService _customerService;

        public LocalAuthenticationMiddleware(RequestDelegate next, ICustomerService customerService)
        {
            _next = next;
            _customerService = customerService;
        }

        public async Task InvokeAsync(HttpContextCore context)
        {
            if (context.Request.Path.ToString().StartsWith("/Authentication/Login"))
            {
                CreateClaimsPrincipal(context);

                await SaveCustomerDetailsAsync();

                var userCookie = new HttpCookie("LocalAuthentication") { Expires = DateTime.Now.AddDays(1) };

                HttpContextWeb.Current.Response.Cookies.Add(userCookie);

                context.Response.Redirect("/");
                return;
            }
            else if (HttpContextWeb.Current.Request.Cookies["LocalAuthentication"] != null)
            {
                CreateClaimsPrincipal(context);

                await SaveCustomerDetailsAsync();

                await _next(context);
            }
            else
            {
                await _next(context);
            }
        }

        private void CreateClaimsPrincipal(HttpContextCore context)
        {
            var identity = new ClaimsIdentity("Application");

            identity.AddClaim(new Claim(ClaimTypes.Name, "bookstoreuser"));
            identity.AddClaim(new Claim("nameidentifier", UserId));
            identity.AddClaim(new Claim("given_name", "Bookstore"));
            identity.AddClaim(new Claim("family_name", "User"));
            identity.AddClaim(new Claim(ClaimTypes.Role, "Administrators"));

            context.User = new ClaimsPrincipal(identity);
        }

        private async Task SaveCustomerDetailsAsync()
        {
            var identity = (ClaimsIdentity)HttpContextWeb.Current.User.Identity;

            var dto = new CreateOrUpdateCustomerDto(
                identity.FindFirst("nameidentifier").Value,
                identity.Name,
                identity.FindFirst("given_name").Value,
                identity.FindFirst("family_name").Value);

            await _customerService.CreateOrUpdateCustomerAsync(dto);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class LocalAuthenticationMiddlewareExtensions
    {
        public static IApplicationBuilder UseLocalAuthentication(this IApplicationBuilder builder, ICustomerService customerService)
        {
            return builder.UseMiddleware<LocalAuthenticationMiddleware>(customerService);
        }
    }
}