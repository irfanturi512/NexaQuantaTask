using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MicroServices.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SpaServices.Webpack;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
//using Microsoft.OpenApi.Models;
using ReactCrudDemo.Authorization;
using ReactCrudDemo.Models;
using ReactCrudDemo.Services;

namespace ReactCrudDemo
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddMvc();
            services.AddDbContext<myTestDBContext>(
    options => options.UseSqlServer(
        Configuration.GetConnectionString("ReacttestConnetionString")
        )
    );
            services.AddIdentity<ApplicationUser, IdentityRole>()
       .AddEntityFrameworkStores<myTestDBContext>()
       .AddDefaultTokenProviders();
            services.AddScoped<IProductDataAccessLayer,ProductDataAccessLayer>();

            //services.AddAuthentication();


            // Register Swagger
            //services.AddSwaggerGen(c =>
            //{
            //    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Your API", Version = "v1" });
            //});

            // configure DI for application services
            services.AddScoped<IJwtUtils, JwtUtils>();

            // Add Authentication for JWT
            services.AddAuthentication((options =>
            {
                // Set the default scheme for authentication (JWT for APIs)
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            )
                .AddJwtBearer(options =>
                {
                    options.RequireHttpsMetadata = false;
                    options.SaveToken = true;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = "",
                        ValidAudience = "",
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes("fgdsfgsdfgsdgertergzdfg"))
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnChallenge = context =>
                        {
                            context.Response.StatusCode = 401;
                            context.Response.ContentType = "application/json";
                            return context.Response.WriteAsync("{\"error\":\"Unauthorized\"}");
                        }
                    };
                });
            services.AddAuthorization();

            //services.AddControllers();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICSVParserService, CsvParserService>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            app.UseAuthentication();
            app.UseMiddleware<JwtMiddleware>();
            // Enable middleware to serve generated Swagger as a JSON endpoint
            //app.UseSwagger();

            //// Enable middleware to serve Swagger UI (HTML, JS, CSS, etc.)
            //app.UseSwaggerUI(c =>
            //{
            //    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Your API V1");
            //    c.RoutePrefix = string.Empty; // Makes Swagger UI accessible at the root (optional)
            //});


            if (env.IsDevelopment())
            {

                app.UseDeveloperExceptionPage();
                app.UseWebpackDevMiddleware(new WebpackDevMiddlewareOptions
                {
                    HotModuleReplacement = true,
                    ReactHotModuleReplacement = true
                });
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
            }

            app.UseStaticFiles();
            //  app.UseAuthentication();
            //app.use();

     
            //app.UseAuthorization();

            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Home}/{action=Index}/{id?}");

                //routes.MapSpaFallbackRoute(
                //    name: "spa-fallback",
                //    defaults: new { controller = "Home", action = "Index" });
            });
            
        }
    }
}
