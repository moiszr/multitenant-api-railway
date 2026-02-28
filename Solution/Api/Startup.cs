using Application.Interfaces;
using Application.Services;
using Infrastructure.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using System.Text;

namespace Api;

public class Startup
{
    private readonly IConfiguration _configuration;

    public Startup(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();

        services.AddInfrastructureServices(_configuration);
        services.AddScoped<IAuthService, AuthService>();

        ConfigureJwt(services);
        ConfigureSwagger(services);

        services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
        });

        services.AddCors(options =>
        {
            options.AddPolicy("CorsApp", builder =>
            {
                builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
            });
        });

        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
        });
    }

    public void Configure(WebApplication app, IWebHostEnvironment environment)
    {
        app.UseSerilogRequestLogging();
        app.UseForwardedHeaders();

        var enableSwaggerInProductionRaw = ResolveSetting("ENABLE_SWAGGER", "Swagger:EnabledInProduction") ?? "false";
        var enableSwaggerInProduction = bool.TryParse(enableSwaggerInProductionRaw, out var swaggerParsed) && swaggerParsed;

        if (environment.IsDevelopment() || enableSwaggerInProduction)
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        var useHttpsRedirectionRaw = ResolveSetting("USE_HTTPS_REDIRECTION", "Https:UseHttpsRedirection") ?? "false";
        var useHttpsRedirection = bool.TryParse(useHttpsRedirectionRaw, out var httpsParsed) && httpsParsed;
        if (useHttpsRedirection)
        {
            app.UseHttpsRedirection();
        }

        app.UseCors("CorsApp");
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
    }

    private void ConfigureJwt(IServiceCollection services)
    {
        var key = ResolveSetting("JWT_Key", "Jwt:Key")
                  ?? throw new InvalidOperationException("JWT_Key/Jwt:Key is required.");

        var issuer = ResolveSetting("JWT_Issuer", "Jwt:Issuer") ?? "ACT06.Api";
        var audienceRaw = ResolveSetting("JWT_Audience", "Jwt:Audience") ?? "ACT06.Client";
        var saveTokenRaw = ResolveSetting("JWT_SaveToken", "Jwt:SaveToken") ?? "true";
        var requireExpirationRaw = ResolveSetting("JWT_TimeExpiration", "Jwt:TimeExpiration") ?? "true";

        var validAudiences = audienceRaw
            .Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        var saveToken = bool.TryParse(saveTokenRaw, out var saveTokenParsed) && saveTokenParsed;
        var requireExpirationTime = !bool.TryParse(requireExpirationRaw, out var expirationParsed) || expirationParsed;

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    RequireExpirationTime = requireExpirationTime,
                    ValidIssuer = issuer,
                    ValidAudiences = validAudiences,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    ClockSkew = TimeSpan.Zero
                };

                options.SaveToken = saveToken;
            });
    }

    private void ConfigureSwagger(IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "ACT06 MultiTenant API",
                Version = "v1"
            });
        });
    }

    private string? ResolveSetting(string envVariableName, string configKey)
    {
        return Environment.GetEnvironmentVariable(envVariableName)
            ?? _configuration[configKey];
    }
}
