using HRMS.Core.Postgres;
using HRMS.Core.Postgres.Data;
using HRMS.Core.Postgres.Interfaces;
using HRMS.API.Auth;
using HRMS.API.Controllers;
using HRMS.API.Extensions;
using HRMS.API.RegisterDependencies;
using HRMS.Shared.Infrastructure.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using TodoFeature.Application.DTO;
using EmployeeFeature.Application.DTO;
using AttendanceFeature.Application.DTO;
using LeaveFeature.Application.DTO;
using DocumentFeature.Application.DTO;
using PayrollFeature.Application.DTO;
using PerformanceFeature.Application.DTO;
using ExpenseFeature.Application.DTO;
using TrainingFeature.Application.DTO;
using RecruitmentFeature.Application.DTO;

namespace HRMS.API
{
    public class NoCacheFilter : IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
            //we return in case of WebSockets
            if (!context.HttpContext.WebSockets.IsWebSocketRequest)
            {
                context.HttpContext.Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate, max-age=0";
                context.HttpContext.Response.Headers["Pragma"] = "no-cache";
                context.HttpContext.Response.Headers["Expires"] = "-1";
            }
        }

        public void OnActionExecuting(ActionExecutingContext context)
        { }
    }

    public class Startup
    {
        public void Configure(WebApplication app, IWebHostEnvironment env, IConfiguration configuration)
        {
            app.UseForwardedHeaders();

            if (env.IsDevelopment())
                app.UseHttpsRedirection();

            app.UseStaticFiles();

            _ = Task.Run(() =>
            {
                try
                {
                    app.EnsurePostgresDbIsCreated();
                    Console.WriteLine("PostgreSQL database initialized successfully");

                    // Seed default users for each role if they don't exist
                    using var seedScope = app.Services.CreateScope();
                    var db = seedScope.ServiceProvider.GetRequiredService<PostgresDbContext>();
                    var seedUsers = new[]
                    {
                        new { Email = "admin@peoplecore.com",    Name = "Admin User",    Role = "Admin",    Password = "Admin@123"    },
                        new { Email = "manager@peoplecore.com",  Name = "Manager User",  Role = "Manager",  Password = "Manager@123"  },
                        new { Email = "hr@peoplecore.com",       Name = "HR User",       Role = "HR",       Password = "HR@123"       },
                        new { Email = "employee@peoplecore.com", Name = "Employee User", Role = "Employee", Password = "Employee@123" },
                    };
                    foreach (var u in seedUsers)
                    {
                        if (!db.Set<User>().Any(x => x.Email == u.Email))
                        {
                            db.Set<User>().Add(new User
                            {
                                Id           = Guid.NewGuid().ToString(),
                                Email        = u.Email,
                                Name         = u.Name,
                                Role         = u.Role,
                                PasswordHash = AuthController.HashPassword(u.Password),
                                IsActive     = true,
                                CreatedOn    = DateTime.UtcNow,
                            });
                            Console.WriteLine($"Seeded {u.Role} user: {u.Email}");
                        }
                    }
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error initializing PostgreSQL database: {ex.Message}");
                }
            });

            app.UseRouting();
            app.UseRequestTimeouts();
            app.UseCors();
            app.AddMiddleware();
            app.UseAuthentication();
            app.UseAuthorization();

            app.Use(async (context, next) =>
            {
                context.Response.Headers.CacheControl = "no-store, no-cache, must-revalidate, max-age=0";
                context.Response.Headers.Pragma = "no-cache";
                context.Response.Headers.Expires = "-1";
                await next();
            });

            bool enableGraphQLTool = configuration.GetValue<bool>("GraphQL:Tool:Enable", env.IsDevelopment());

            app.MapControllers();
            app.MapGraphQL()
                .WithOptions(options =>
                {
                    options.Tool.Enable = enableGraphQLTool;
                });

            //app.UseVoyager(new VoyagerOptions
            //{
            //    Path = "/voyager",
            //});
        }

        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
                // Trust all proxies — required for Railway/Render where the proxy IP is unknown.
                options.KnownNetworks.Clear();
                options.KnownProxies.Clear();
            });

            services.AddControllers()
                   .AddJsonOptions(options =>
                   {
                       options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                   });

            services.AddEndpointsApiExplorer();

            // Register IHttpClientFactory for proper HttpClient management This prevents socket
            // exhaustion and memory leaks from creating new HttpClient instances
            services.AddHttpClient();

            services.AddInjectionApplication(configuration, [typeof(CreateTodoHandler).Assembly, typeof(CreateEmployeeHandler).Assembly, typeof(CreateAttendanceHandler).Assembly, typeof(CreateLeaveHandler).Assembly, typeof(CreateDocumentHandler).Assembly, typeof(CreatePayrollHandler).Assembly, typeof(CreateGoalHandler).Assembly, typeof(CreateExpenseHandler).Assembly, typeof(CreateTrainingHandler).Assembly, typeof(CreateJobPostingHandler).Assembly]);
            services.AddInjectionPostgres(configuration);
            services.AddModulesDependencyInjection(configuration);

            // Background services are not needed without websocket middleware.

            services.ConfigureApiBehavior();
            services.ConfigureCorsPolicy(configuration);
            services.ConfigureGraphQL(configuration);

            // Register the User table config so EF Core includes it when creating the schema
            services.TryAddEnumerable(ServiceDescriptor.Scoped<IPostgresEntityConfigurator, UserEntityConfigurator>());

            // JWT bearer authentication — validates the token on every protected request
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer           = true,
                        ValidateAudience         = true,
                        ValidateLifetime         = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer              = configuration["Jwt:Issuer"],
                        ValidAudience            = configuration["Jwt:Audience"],
                        IssuerSigningKey         = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!))
                    };
                });

            services.AddMemoryCache();
            services.AddMvc(options =>
            {
                options.Filters.Add(new NoCacheFilter());
            });

            //services.AddApiVersioning(config =>
            //{
            //    config.DefaultApiVersion = new ApiVersion(1, 0);
            //    config.AssumeDefaultVersionWhenUnspecified = true;
            //    config.ApiVersionReader = ApiVersionReader.Combine(
            //        new UrlSegmentApiVersionReader(),
            //        new QueryStringApiVersionReader("version"),
            //        new HeaderApiVersionReader("X-Version")
            //    );
            //});
        }
    }
}
