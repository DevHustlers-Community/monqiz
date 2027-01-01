using Domain.Interfaces;
using Domain.Models;
using FluentValidation;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Persistence.Data;
using Persistence.Repositories;
using Presentation.RealTime;
using Services.Implementation;
using ServicesAbstraction.Interfaces;
using ServicesAbstraction.Interfaces.Email;
using Shared.Dtos.Address;
using Shared.Dtos.Result;
using Shared.Setting;
using Shared.Validators.Address;
using System.Text;

namespace Monqiz.Api
{
    public static class ExtentionServices
    {
        public static void AddMyServices(this IServiceCollection Services, IConfiguration Configuration)
        {
            AddLogicService(Services, Configuration);
            AddDataService(Services, Configuration);
            AddHangfire(Services, Configuration);
        }

        private static void AddLogicService(this IServiceCollection Services, IConfiguration Configuration)
        {
            Services.AddScoped<IUnitOfWork, UnitOfWork>();
            Services.AddScoped<IAddressRepo, AddressRepo>();
            Services.AddScoped<IDataSeeding, DataSeeding>();
            Services.AddScoped<IDonorMatchingRepo, DonorMatchingRepo>();
            Services.AddScoped<INotificationRepo, NotificationRepo>();
            Services.AddScoped<IRefreshTokenRepo, RefreshTokenRepo>();
            Services.AddScoped<IRequestRepo, RequestRepo>();
            Services.AddScoped<IDashboardRepo, DashboardRepo>();

            Services.AddScoped<IHospitalService, HospitalService>();
            Services.AddScoped<IAddressService, AddressService>();
            Services.AddScoped<IRequestService, RequestService>();
            Services.AddScoped<INotificationService, NotificationService>();
            Services.AddScoped<IDonorMatchingService, DonorMatchingService>();
            Services.AddScoped<IFileService, FileService>();
            Services.AddScoped<IUserService, UserService>();
            Services.AddScoped<IAuthService, AuthService>();
            Services.AddScoped<IDashboardService, DashboardService>();
            Services.AddSingleton<IEmailTemplateService, HandlebarsTemplateService>();
            Services.AddScoped<IEmailService, EmailService>();
            Services.AddScoped<IOtpService, OtpService>();

            Services.Configure<EmailSettings>(Configuration.GetSection("EmailSettings"));
            Services.AddSingleton<IOptions<Admin>>(_ =>
            {
                var adminSection = Configuration.GetSection("Admin");
                return Options.Create(new Admin
                {
                    Email = adminSection["Email"]!,
                    Password = adminSection["Password"]!,
                    FirstName = adminSection["FirstName"]!,
                    LastName = adminSection["LastName"]!,
                    PhoneNumber = adminSection["PhoneNumber"]!,
                    UserName = adminSection["UserName"]!
                });
            });
            Services.AddSingleton<IOptions<JWT>>(_ =>
            {
                var jwtSection = Configuration.GetSection("Jwt");
                var issuer = jwtSection["Issuer"] ?? string.Empty;
                var audience = jwtSection["Audience"] ?? string.Empty;
                var secretKey = jwtSection["SecretKey"] ?? jwtSection["Key"] ?? string.Empty;
                double.TryParse(jwtSection["ExpirationInMinutes"] ?? jwtSection["DurationInMinutes"], out var exp);
                return Options.Create(new JWT(issuer, audience, secretKey, exp));
            });

            // Password Security
            Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

            // Validators
            Services.AddScoped<IValidator<AddressFilter>, AddressFilterValidator>();

            // SignelR
            Services.AddSignalR();
            Services.AddScoped<INotificationPublisher, NotificationsPublisher>();
        }

        private static void AddDataService(this IServiceCollection Services, IConfiguration Configuration)
        {
            Services.AddDbContext<MonqizDbContext>(options =>
            {
                options.UseSqlServer(
                   Configuration.GetConnectionString("DefaultConnection"));
            });

            Services.AddIdentity<User, IdentityRole<Guid>>(option =>
            {
                option.Password.RequireNonAlphanumeric = true;
                option.Password.RequireLowercase = true;
                option.Password.RequireUppercase = true;
                option.Password.RequireDigit = true;
                option.User.RequireUniqueEmail = true;
            }).AddEntityFrameworkStores<MonqizDbContext>()
            .AddDefaultTokenProviders();

            Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(e => e.Value?.Errors.Count > 0)
                        .ToDictionary(e => e.Key, e => e.Value!.Errors.Select(x => x.ErrorMessage).ToArray());

                    return new BadRequestObjectResult(ApiResponse<object>.Failure("Validation failed.", errors));
                };
            });

            // JWT Authentication
            var jwtSettings = Configuration.GetSection("Jwt");
            var secretKey = jwtSettings["Key"]
                ?? throw new InvalidOperationException("JWT Key is missing.");

            Services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtSettings["Issuer"],

                        ValidateAudience = true,
                        ValidAudience = jwtSettings["Audience"],

                        ValidateLifetime = true,

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(secretKey)),

                        ClockSkew = TimeSpan.Zero
                    };
                    // More configuration to SignelR
                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            var accessToken = context.Request.Query["access_token"];
                            var path = context.HttpContext.Request.Path;

                            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                                context.Token = accessToken;

                            return Task.CompletedTask;
                        }
                    };
                });
        }

        private static void AddHangfire(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHangfire(config =>
            {
                config.UseSqlServerStorage(configuration.GetConnectionString("DefaultConnection"));
            });
            services.AddHangfireServer();
        }
    }
}