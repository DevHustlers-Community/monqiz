using Domain.Interfaces;
using FluentValidation;
using Hangfire;
using Microsoft.OpenApi;
using Presentation.Hubs;
using Scalar.AspNetCore;
using Shared.Validators.Auth;

namespace Monqiz.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        #region Add services to the container

        builder.Services.AddMyServices(builder.Configuration);
        builder.Services.AddControllers();
        builder.Services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, context, cancellationToken) =>
            {
                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
                document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Enter your JWT token"
                };

                document.Security ??= [];
                document.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });

                return Task.CompletedTask;
            });
        });

        builder.Services.AddMemoryCache();

        builder.Services.AddAuthorization();
        builder.Services.AddValidatorsFromAssemblyContaining<RegisterDtoValidator>();

        #endregion Add services to the container

        var app = builder.Build();
        using var scope = app.Services.CreateScope();
        var objectOfDataSeeding = scope.ServiceProvider.GetRequiredService<IDataSeeding>();
        await objectOfDataSeeding.DataSeed();

        #region Middlewares

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
            app.UseHangfireDashboard("/hangfire");
        }
        app.UseStaticFiles();
        app.UseHttpsRedirection();
        app.UseMiddleware<GlobalExceptionMiddleware>();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
        app.MapHub<NotificationHub>("/hubs/notifications");

        #endregion Middlewares

        app.Run();
    }
}