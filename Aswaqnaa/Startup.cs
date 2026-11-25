using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using System.Security.Claims;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using System.IO;
using Microsoft.AspNetCore.Authentication;
using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using AswaqnaBLL.IRepository;
using AswaqnaBLL.Repository;
using AswaqnaDAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using AswaqnaDAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;

namespace Aswaqnaa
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
            services.AddHostedService<Aswaqnaa.Help.AdvertisingRenewalWorker>();
            if(string.IsNullOrWhiteSpace(Configuration.GetConnectionString("AswaknaDB")))throw new InvalidOperationException("Configure ConnectionStrings:AswaknaDB using deployment settings before starting the application.");

            services.AddLocalization();
            services.AddMemoryCache();
            services.AddSingleton<Aswaqnaa.Help.LoginAttemptGuard>();
            services.AddRateLimiter(options=>
            {
                options.GlobalLimiter=PartitionedRateLimiter.Create<HttpContext,string>(context=>
                {
                    var route=context.Request.RouteValues;
                    var area=route["area"]?.ToString();
                    var path=("/"+(string.IsNullOrEmpty(area)?"":area+"/")+route["controller"]+"/"+route["action"]).ToLowerInvariant();
                    if(!HttpMethods.IsPost(context.Request.Method))return RateLimitPartition.GetNoLimiter("read");
                    var network=context.Connection.RemoteIpAddress?.ToString()??"unknown";
                    if(path=="/login/creatnewuser" || path=="/login/creatnewclient")
                        return RateLimitPartition.GetFixedWindowLimiter("signup:"+network,_=>new FixedWindowRateLimiterOptions{PermitLimit=Configuration.GetValue<int?>("Security:RegistrationPermitLimit")??20,Window=TimeSpan.FromHours(1),QueueLimit=0});
                    var actor=context.User.FindFirstValue(ClaimTypes.PrimarySid)??network;
                    if(path=="/userrequest/send")return RateLimitPartition.GetFixedWindowLimiter("chat:"+actor,_=>new FixedWindowRateLimiterOptions{PermitLimit=30,Window=TimeSpan.FromMinutes(1),QueueLimit=0});
                    if(path=="/admin/clientdocument/upload" || path=="/admin/order/create" || path=="/admin/order/edit" || path=="/admin/user/edituserprofile")
                        return RateLimitPartition.GetFixedWindowLimiter("upload:"+actor,_=>new FixedWindowRateLimiterOptions{PermitLimit=30,Window=TimeSpan.FromMinutes(10),QueueLimit=0});
                    return RateLimitPartition.GetNoLimiter("other");
                });
                options.OnRejected=async(context,token)=>
                {context.HttpContext.Response.StatusCode=429;context.HttpContext.Response.Headers["Retry-After"]=(context.Lease.TryGetMetadata(MetadataName.RetryAfter,out var wait)?Math.Max(1,(int)Math.Ceiling(wait.TotalSeconds)):60).ToString(System.Globalization.CultureInfo.InvariantCulture);context.HttpContext.Response.ContentType="text/plain; charset=utf-8";await context.HttpContext.Response.WriteAsync(AswaqnaDAL.Resources.ValidationMessages.SecurityRateLimited,token);};
            });
            services.Configure<ForwardedHeadersOptions>(options=>
            {
                options.ForwardedHeaders=ForwardedHeaders.XForwardedFor|ForwardedHeaders.XForwardedProto;
                foreach(var value in Configuration.GetSection("Security:KnownProxies").Get<string[]>()??Array.Empty<string>())
                {if(!System.Net.IPAddress.TryParse(value,out var address))throw new InvalidOperationException("Invalid trusted proxy address.");options.KnownProxies.Add(address);}
            });
            var keys=Configuration["DataProtection:KeysPath"];
            if(!string.IsNullOrWhiteSpace(keys))
            {
                var directory=Path.GetFullPath(keys);
                if(directory.Contains(Path.DirectorySeparatorChar+"wwwroot"+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase) || new DirectoryInfo(directory).Name.Equals("wwwroot",StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Data protection keys must be stored outside wwwroot.");
                var protection=services.AddDataProtection().SetApplicationName("BetterFuture.Mvc").PersistKeysToFileSystem(new DirectoryInfo(directory));
                if(OperatingSystem.IsWindows())protection.ProtectKeysWithDpapi();
            }
            services.AddOptions<CookieAuthenticationOptions>(CookieAuthenticationDefaults.AuthenticationScheme).Configure<IWebHostEnvironment>((options,environment)=>options.Cookie.SecurePolicy=environment.IsDevelopment()?CookieSecurePolicy.SameAsRequest:CookieSecurePolicy.Always);
            services.AddAntiforgery(options=>options.HeaderName="X-CSRF-TOKEN");
            services.AddOptions<Microsoft.AspNetCore.Antiforgery.AntiforgeryOptions>().Configure<IWebHostEnvironment>((options,environment)=>options.Cookie.SecurePolicy=environment.IsDevelopment()?CookieSecurePolicy.SameAsRequest:CookieSecurePolicy.Always);
            services.AddScoped<Aswaqnaa.Help.GuestInterestAccess>();
            services.AddScoped<Aswaqnaa.Help.PropertyThumbnailStorage>();
            services.AddScoped<Aswaqnaa.Help.AdminAccess>();
            services.Configure<RequestLocalizationOptions>(options =>
            {
                var arabic = new CultureInfo("ar");
                arabic.DateTimeFormat.Calendar = new GregorianCalendar();
                // Keep existing HTML numeric fields and posted prices compatible with ICU on .NET 8.
                arabic.NumberFormat.NumberDecimalSeparator = ".";
                arabic.NumberFormat.NumberGroupSeparator = ",";
                var cultures = new[] { arabic, new CultureInfo("en") };
                options.DefaultRequestCulture = new RequestCulture(arabic);
                options.SupportedCultures = cultures;
                options.SupportedUICultures = cultures;
                options.RequestCultureProviders.Clear();
                options.RequestCultureProviders.Add(new CookieRequestCultureProvider());
            });

            services.AddControllersWithViews(options => { options.ModelBinderProviders.Insert(0,new Aswaqnaa.Help.MobileNumberBinderProvider()); options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()); options.Filters.Add<Aswaqnaa.Help.LegacyImageValidationFilter>(); options.Filters.Add<Aswaqnaa.Help.ClientUserAccessFilter>(); options.Filters.Add<Aswaqnaa.Help.AdminAccessFilter>(); options.Filters.Add<Aswaqnaa.Help.OrderHistoryCaptureFilter>(); })
                .AddViewLocalization()
                .AddDataAnnotationsLocalization()
                .AddNewtonsoftJson(options =>
                     options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);

            
            services.AddDbContext<AswaknaContext>(options =>
            options.UseSqlServer(Configuration.GetConnectionString("AswaknaDB")));

            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Login/Index";
                    options.AccessDeniedPath = "/admin/Home/AccessDenied";
                    options.LogoutPath = "/admin/Login/Logout";
                    options.Cookie.HttpOnly=true;
                    options.Cookie.SameSite=SameSiteMode.Lax;

                    options.ExpireTimeSpan=TimeSpan.FromHours(8);
                    options.Events.OnValidatePrincipal=Aswaqnaa.Help.AccountCookieEvents.Validate;
                });


            services.AddScoped<IRepository<Industries>, IndustryRepository>();
            services.AddScoped<IRepository<Categories>, CategoryRepository>();
            services.AddScoped<IRepository<ProductsOrServices>, ProductOrServiceRepository>();

            services.AddScoped<IRepository<Clients>, ClientRepository>();
            services.AddScoped<IClientRepository, ClientRepository>();
            services.AddScoped<IRepository<Fields>, FieldRepository>();
            services.AddScoped<IRepository<ProductFields>, ProductFieldRepository>();
            services.AddScoped<IRepository<ProductData>, ProductDataRepository>();
            services.AddScoped<IRepository<Offers>, OfferRepository>();
            services.AddScoped<IRepository<Features>, FeatureRepository>();
            services.AddScoped<IRepository<FeaturesClients>, FeatureClientRepository>();
            services.AddScoped<IRepository<Requests>, RequestRepository>();
            services.AddScoped<IRepository<Countres>, CountresRepositry>();
            services.AddScoped<IRepository<Cites>,CityRepository >();
            services.AddScoped<IRepository<Areaes>, AreaRepository>();
            services.AddScoped<IRepository<Governorates>, GovernoratRepository>();
            services.AddScoped<IRepository<Subscription>, SubscriptionRepository>();
            services.AddScoped<IRepository<Subscriptiontype>, SubscriptiontypeRepository>();
            services.AddScoped<IRepository<FetureSubscription>, FetureSubscriptionRepository>();
            services.AddScoped<IRepository<Orders>, OrderRepository>();
            services.AddScoped<IRepository<TypeOfOrder>, TypeOfOrderRepository>();
            services.AddScoped<IRepository<ClientType>, ClientTypeRepository>();
            services.AddScoped<IRepository<DocumentType>, DocumentTypeRepository>();
            services.AddScoped<IRepository<ClientTypeDocument>, ClientTypeDocumentRepository>();
            services.AddScoped<IClientDocumentRepository, ClientDocumentRepository>();
            services.AddScoped<IRepository<ClientUserRole>, ClientUserRoleRepository>();
            services.AddScoped<Aswaqnaa.Help.ListingImageStorage>();
            services.AddScoped<Aswaqnaa.Help.AdvertiserImageStorage>();
            services.AddScoped<IClientSubscriptionRepository, ClientSubscriptionRepository>();
            services.AddScoped<IClientUserRepository, ClientUserRepository>();
            services.AddScoped<Aswaqnaa.Help.ClientUserAccessFilter>();
            services.AddScoped<Aswaqnaa.Help.OrderHistoryCaptureFilter>();
            services.AddScoped<IOrderHistoryRepository, OrderHistoryRepository>();
            services.AddScoped<Aswaqnaa.Help.ClientOrderAccessFilter>();
            services.AddScoped<Aswaqnaa.Help.ClientDocumentStorage>();
            services.AddScoped<IRepository<ImageOrder>, ImageOrderRepostory>();
            services.AddScoped<IRepository<FaildsOrder>, OrderFaildsRepository>();
            services.AddScoped<IRequestDetailsRepository, RequestDetailsRepository>();
            services.AddScoped<IRepository<RequestDetails>, RequestDetailsRepository>();
            services.AddScoped<IProductDataRepository, ProductDataRepository>();
            services.AddScoped<IRepository<AppUsers>, UserRepository>();
            services.AddScoped<IRepository<Rating>, RatingRepository>();

            services.AddScoped<IRatingRepository, RatingRepository>();
            services.AddScoped<IOffers, OfferRepository>();
            services.AddScoped<IUser, UserRepository>();
            services.AddScoped<IProductField, ProductFieldRepository>();

            services.AddScoped<ILoginRepository<AppUsers>, LoginRepository>();
            services.AddScoped<IUserRequest, UserRequest1>();
            services.AddScoped<IClientPackageRequestRepository, ClientPackageRequestRepository>();
            services.AddScoped<ISavedOrders, AswaqnaBLL.Repository.SavedOrder>();

            services.AddScoped<IRepository<CLientFeatureSubscription>, CLientFeatSubscription>();


            services.AddDistributedMemoryCache();
            services.AddSession(options=>{options.Cookie.HttpOnly=true;options.Cookie.SameSite=SameSiteMode.Lax;options.IdleTimeout=TimeSpan.FromMinutes(30);});
            services.AddOptions<SessionOptions>().Configure<IWebHostEnvironment>((options,environment)=>options.Cookie.SecurePolicy=environment.IsDevelopment()?CookieSecurePolicy.SameAsRequest:CookieSecurePolicy.Always);

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseForwardedHeaders();
            if(!env.IsDevelopment())app.UseHttpsRedirection();
            app.Use(async(context,next)=>
            {
                context.Response.Headers["X-BetterFuture-Release"]="20261109-account-access";
                context.Response.Headers["X-Content-Type-Options"]="nosniff";
                context.Response.Headers["Referrer-Policy"]="strict-origin-when-cross-origin";
                context.Response.Headers["X-Frame-Options"]="SAMEORIGIN";
                context.Response.Headers["Content-Security-Policy"]="frame-ancestors 'self'; object-src 'none'; base-uri 'self'";
                context.Response.OnStarting(()=>
                {
                    var path=context.Request.Path.Value??"";
                    if(context.User.Identity?.IsAuthenticated==true && !new[]{"/css/","/js/","/images/","/fonts/","/lib/","/assets/","/PropertyImage/Thumbnail"}.Any(prefix=>path.StartsWith(prefix,StringComparison.OrdinalIgnoreCase)))context.Response.Headers["Cache-Control"]="no-store";
                    return Task.CompletedTask;
                });
                await next();
            });
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            app.UseStaticFiles(new StaticFileOptions{OnPrepareResponse=c=>{
                var path=c.Context.Request.Path.Value??"";
                if(new[]{"/css/","/js/","/assets/","/lib/","/fonts/","/images/brand/"}.Any(p=>path.StartsWith(p,StringComparison.OrdinalIgnoreCase)))
                    c.Context.Response.Headers["Cache-Control"]=c.Context.Request.Query.ContainsKey("v")?"public,max-age=31536000,immutable":"public,max-age=3600";
            }});

            app.UseRequestLocalization(app.ApplicationServices
                .GetRequiredService<IOptions<RequestLocalizationOptions>>().Value);

            app.UseRouting();

            app.UseAuthentication();

            app.UseAuthorization();
            app.UseRateLimiter();

            app.UseSession();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                   name: "areaRoute",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
