using System.Globalization;
using Microsoft.AspNetCore.Localization;
using APIServices.IRepositories;
using APIServices.Repositories;
using AswaqnaDAL.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace AkarkAPI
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
            if(string.IsNullOrWhiteSpace(Configuration.GetConnectionString("AswaknaDB")))throw new InvalidOperationException("Configure ConnectionStrings:AswaknaDB using deployment settings before starting the application.");
            services.AddScoped<AkarkAPI.Help.OrderHistorySourceFilter>();
            services.AddControllers(options=>options.Filters.Add<AkarkAPI.Help.OrderHistorySourceFilter>());
            services.AddDbContext<AswaknaContext>(options =>
                options.UseSqlServer(Configuration.GetConnectionString("AswaknaDB")));

            // Referenced MVC assemblies provide shared code, never additional API endpoints.
            services.AddControllers().ConfigureApplicationPartManager(manager=>
            {
                foreach(var part in manager.ApplicationParts.Where(p=>p.Name=="Aswaqnaa").ToList())manager.ApplicationParts.Remove(part);
            });

            services.AddScoped<IRepositoryWrapper, RepositoryWrapper>();

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo { Title = "Akark Api Doc", Version = "v1" });
            });
            services.AddControllersWithViews()
    .AddNewtonsoftJson(options =>
    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
);
            services.AddCors(allowsites => {
                allowsites.AddPolicy("AllowOrigin", options => options.AllowAnyOrigin());
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Akark Api Doc");
                    //c.RoutePrefix = string.Empty;
                });
            }
           
            if(!env.IsDevelopment())
            {
                app.UseExceptionHandler(handler=>handler.Run(async context=>{context.Response.StatusCode=500;await Microsoft.AspNetCore.Http.HttpResponseJsonExtensions.WriteAsJsonAsync(context.Response,new{Message=AswaqnaDAL.Resources.Messages.SaveFailed});}));
                app.UseHsts();app.UseHttpsRedirection();
            }
            app.Use(async(context,next)=>{context.Response.Headers["X-Content-Type-Options"]="nosniff";context.Response.Headers["Referrer-Policy"]="strict-origin-when-cross-origin";await next();});

            var arabic = new CultureInfo("ar");
                arabic.DateTimeFormat.Calendar = new GregorianCalendar();
                // Keep existing HTML numeric fields and posted prices compatible with ICU on .NET 8.
                arabic.NumberFormat.NumberDecimalSeparator = ".";
                arabic.NumberFormat.NumberGroupSeparator = ",";
                var cultures = new[] { arabic, new CultureInfo("en") };
            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture(arabic),
                SupportedCultures = cultures,
                SupportedUICultures = cultures
            });

            app.UseRouting();
            app.UseCors();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
