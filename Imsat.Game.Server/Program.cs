using Imsat.Game.Keycloak;
using Imsat.Game.Model;
using Imsat.Game.Server.HealthCheck;
using Imsat.Game.Server.Helpers;
using Imsat.Game.Server.KeyCloak;
using Imsat.Game.Server.Model;
using Imsat.Game.Server.Model.DbContexts;
using Imsat.Game.Server.Model.Entities;
using Imsat.Game.Server.Model.GameStorage;
using Imsat.Game.Server.Model.Minio;
using Imsat.Game.Server.Services;
using Imsat.Game.Server.Services.Implementation;
using Imsat.Game.Server.Settings;
using Imsat.Game.Server.WebApi;
using Imsat.Web.Keycloak;
using KeyCloak;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.StaticFiles.Infrastructure;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Office.Interop.Excel;
using Minio;
using Newtonsoft.Json.Converters;
using Npgsql;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;


//TODO
//Роли и донастройка кейклоки
//В случае не удачной авторизации пользователь должен быть перенаправлен обратно на страницу логирования, а не на главную
//Подгружать всех юзеров при открытии страницы создания сценария сразу
//Заменить wpf на web
//Удалить старое wpf



Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var builder = WebApplication.CreateBuilder(args);
builder.Configuration
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

var configuration = builder.Configuration;
var kkConfig = new KeycloakSettings().FromConfiguration(configuration.GetSection("Keycloak")); //todo not beautiful
builder.Services.AddSingleton(kkConfig);
//builder.Services.Configure<KeycloakSettings>(builder.Configuration.GetSection("Keycloak"));
builder.Services.AddHttpClient<KeycloakApi>();
builder.Services.AddHttpClient<KeycloakConfigService>();
using var scope = builder.Services.BuildServiceProvider().CreateScope();
var configService = scope.ServiceProvider.GetRequiredService<KeycloakConfigService>();
var kcConfigs = await configService.GetConfigurationAsync();

builder.Services.AddScoped(op =>
{
    var keycloakConfigService = op.GetRequiredService<KeycloakConfigService>();
    return keycloakConfigService.GetConfigurationAsync().GetAwaiter().GetResult();
});

builder.Services.Configure<CommonSettings>(builder.Configuration.GetSection(nameof(CommonSettings)));
builder.Services.Configure<ConfigTokenService.WhiteListSettings>(
    builder.Configuration.GetSection(
        $"{nameof(ConfigTokenService)}:{nameof(ConfigTokenService.WhiteListSettings)}"));
builder.Services.AddHttpClient<ProjectKeycloakApi>(opts =>
{
    opts.DefaultRequestHeaders.Clear();
    opts.BaseAddress = new Uri(kcConfigs.BaseAddress);
    opts.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
});
var connectionString = builder.Configuration.GetConnectionString("PostgresConnection");
builder.Services.AddDbContext<GamePlanDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddDbContext<LoggingDbContext>(options =>
{
    options.LogTo(x => Debug.Print(x));
    options.UseNpgsql(connectionString);
});
var minioConfig = builder.Configuration.GetSection("Minio");
builder.Services.AddSingleton<IMinioClient>(sp =>
{
    var client = new MinioClient()
        .WithEndpoint(minioConfig["Endpoint"])
        .WithCredentials(minioConfig["AccessKey"], minioConfig["SecretKey"])
        .WithSSL(bool.Parse(minioConfig["UseSSL"] ?? "false"))
        .Build();
    return client;
});
builder.Services.AddDbContext<TrainingDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddCors(opts =>
{
    opts.AddDefaultPolicy(pb => pb
    .WithOrigins(new[] { "http://localhost:5176" })
    //.AllowAnyOrigin()
    .AllowCredentials()
    .AllowAnyHeader()
    .AllowAnyMethod()
    );
});

StorageType storageType = (StorageType)System.Enum.Parse(typeof(StorageType), builder.Configuration.GetRequiredSection("StorageType").Value);
switch (storageType)
{
    case StorageType.VTD:
        //builder.Services.AddScoped<IGamePlanRepository, VtdGameRepository>();
        throw new ArgumentException();
    case StorageType.Test:
        //builder.Services.AddScoped<IGamePlanRepository, TestGameRepository>();
        throw new ArgumentException();
    case StorageType.DB:
        builder.Services.AddScoped<IGamePlanRepository, DbGameRepository>();
        break;
}
builder.Services.AddScoped<TokenReaderService>();

var config = TypeAdapterConfig.GlobalSettings.Clone();
new RegisterMapper().Register(config);
builder.Services.AddSingleton(config);
builder.Services.AddMapster();

////Добавляем аутентификацию JWT Bearer и тестовая схема аунтификации
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = "Custom";
})
    .AddScheme<AuthenticationSchemeOptions, CustomAuthenticationHandler>("Custom", "Custom", op => { })
    .AddJwtBearer(options =>
    {
        //Адрес Keycloak для получения ключей подписи для проверки
        options.Authority = kcConfigs.Authority;
        // Аудитория (клиент, для которого выпущен токен)
        //options.Audience = kcConfigs.Audience;
        // Для разработки можно отключить HTTPS
        options.RequireHttpsMetadata = kcConfigs.RequireHttps;
        options.MetadataAddress = kcConfigs.Metadata;
        // Валидация токена
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            //ValidAudience = kcConfigs.Audience,
            ValidIssuer = kcConfigs.Authority,
            ValidateLifetime = true,
        };

        //логирование для отладки
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine($"Authentication failed: {context.Exception.Message}");
                return Task.CompletedTask;
            },
            OnTokenValidated = context =>
            {
                Console.WriteLine($"Token validated for: {context.Principal?.Identity?.Name}");
                return Task.CompletedTask;
            }
        };
    });




builder.Services.AddTransient<IClaimsTransformation, MyClaimsTransformation>();
//builder.Services.AddTransient<IClaimsTransformation, ClaimsTransformation>();
var commonSettings = builder.Configuration.GetSection(nameof(CommonSettings)).Get<CommonSettings>();
var logConfig = builder.Configuration.GetSection("Logging:LogLevel").Get<LogConfig>();

builder.Services.AddScoped<ITokenService, ConfigTokenService>();
builder.Services.AddScoped<IFileStorageService, MinioFileStorageService>();
builder.Services.AddScoped<WebNodeJsVtdApi>();
builder.Services.AddScoped<EKPTDBaseStructureManager>();
builder.Services.AddSingleton<VtdRegistrationService>();
builder.Services.AddSingleton(commonSettings);
builder.Services.AddSingleton<JoinMemberService>();
builder.Services.AddSingleton<GameModel>();
builder.Logging.AddProvider(new DbLoggerProvider(builder.Services.BuildServiceProvider(), logConfig));
builder.Services.AddHostedService<BackgroundGameCleaner>();
builder.Services.AddHostedService<ScopedBackgroundService>();
builder.Services.AddScoped<IScopedProcessingService, BackgroundLogCleaner>();
builder.Services.AddSingleton<BackgroundWorkerQueue>();
builder.Services.AddHostedService<LongRunningService>();

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllers(options =>
    {
        options.OutputFormatters.RemoveType<StringOutputFormatter>();
        options.Conventions.Add(new RouteTokenTransformerConvention(new KebabCaseParameterTransformer()));
    })
    .AddNewtonsoftJson(x =>
    {
        x.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
        x.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
        x.SerializerSettings.Converters.Add(new StringEnumConverter());
    })
    .AddXmlSerializerFormatters()
    //.AddApplicationPart(ThisAssembly)
    ;
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});



builder.Services.AddHealthChecks()
    .AddCheck<LivenesCheck>("Live", HealthStatus.Degraded, tags: new[] { "live" })
    .AddDbContextCheck<GamePlanDbContext>("Game", HealthStatus.Unhealthy, new[] { "ready" });
builder.Services.AddHttpContextAccessor();

var app = builder.Build();
//await TempDbHandler();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    //app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

UseExceptionHandler(app);



if (app.Environment.IsProduction())
{
    //https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/proxy-load-balancer?view=aspnetcore-6.0
    //https://stackoverflow.com/questions/72488243/openidconnect-redirects-to-http-instead-of-https
    app.UseForwardedHeaders();
    //app.Use((context, next) =>
    //{
    //    context.Request.Scheme = "https";
    //    return next();
    //});
}

//app.UseHttpsRedirection();



app.UseStaticFiles();

app.UseRouting();


app.UseAuthentication();
app.UseAuthorization();


app.MapHealthChecks("/health", new HealthCheckOptions()
{
    Predicate = check => check.Tags.Contains("live")
});
app.MapHealthChecks("/ready", new HealthCheckOptions()
{
    Predicate = check => check.Tags.Contains("ready")
});
app.UseCors();
//app.UseHttpLogging();
app.MapRazorPages();
app.MapControllers();

//app.MapGet("/Account/Logout", async httpContext =>
//{
//    //var siteCookies = httpContext.Request.Cookies;//.Where(c => c.Key.Contains(".AspNetCore.") || c.Key.Contains("Microsoft.Authentication"));
//    //foreach (var cookie in siteCookies)
//    //{
//    //    httpContext.Response.Cookies.Delete(cookie.Key);
//    //}

//    await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme, new AuthenticationProperties() { RedirectUri = "/" });
//    await httpContext.SignOutAsync(OpenIdConnectDefaults.AuthenticationScheme, new AuthenticationProperties() { RedirectUri = "/" });

//});


if (!await MigrateDatabase(app))
{
    return;
}

app.Run();



//async Task<KeycloakSettings> GetKeycloakConfigs(ConfigurationManager configuration)
//{
//    var kcStartupSettings = new KeycloakSettings().FromConfiguration(configuration.GetSection("Keycloak"));

//    try
//    {
//        var configs = await KeycloakApi.GetMetadata(kcStartupSettings.Metadata);
//        kcStartupSettings.AddWellKnownConfigs(configs);
//        return kcStartupSettings;
//    }
//    catch
//    {
//        return kcStartupSettings;
//    }

//} 


void UseExceptionHandler(WebApplication app)
{
    if (app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler(error =>
        {
            error.Run(async context =>
            {
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";
                var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
                if (contextFeature != null)
                {
                    var gameId = context.Request.Query["gameId"].FirstOrDefault();
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    logger.LogError(contextFeature.Error, "gameId: {id},{error}", gameId, contextFeature.Error);
                    var message = $"Internal Server Error: {contextFeature.Error.Message}{Environment.NewLine}InnerException:{contextFeature.Error.InnerException?.Message} ";

                    await context.Response.WriteAsJsonAsync(new
                    {
                        StatusCode = context.Response.StatusCode,
                        Message = message,
                    });
                }
            });
        });
    }
    if (app.Environment.IsProduction())
    {
        app.UseExceptionHandler(error =>
        {
            error.Run(async context =>
            {
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";
                var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
                if (contextFeature != null)
                {
                    var gameId = context.Request.Query["gameId"].FirstOrDefault();
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    logger.LogError(contextFeature.Error, "gameId: {id},{error}", gameId, contextFeature.Error);
                    var message = "Internal Server Error";
                    switch (contextFeature.Error)
                    {
                        case InvalidOperationException:
                            {
                                if (
                                contextFeature.Error.Source == string.Join(".", nameof(Microsoft), nameof(Microsoft.IdentityModel), nameof(Microsoft.IdentityModel.Protocols)) && contextFeature.Error?.InnerException?.Message?.StartsWith("IDX20804") == true)
                                    message += ": Identity server unavaliable";
                            }
                            break;
                    }

                    await context.Response.WriteAsJsonAsync(new
                    {
                        StatusCode = context.Response.StatusCode,
                        Message = message,
                    });
                }
            });
        });
    }
}

async Task<bool> MigrateDatabase(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    await using var gameContext = scope.ServiceProvider.GetRequiredService<GamePlanDbContext>();
    await using var logContext = scope.ServiceProvider.GetRequiredService<LoggingDbContext>();
    await using var trainingDbContext = scope.ServiceProvider.GetRequiredService<TrainingDbContext>();

    try
    {
        await gameContext.Database.MigrateAsync();
        ReloadTypes(gameContext);
        await logContext.Database.MigrateAsync();
        ReloadTypes(logContext);
        await trainingDbContext.Database.MigrateAsync();
        ReloadTypes(trainingDbContext);
        return true;
    }
    catch
    {
        return false;
    }
}

void ReloadTypes(DbContext context)
{
    if (context.Database.GetDbConnection() is NpgsqlConnection npgsqlConnection)
    {
        npgsqlConnection.Open();
        try
        {
            npgsqlConnection.ReloadTypes();
        }
        finally
        {
            npgsqlConnection.Close();
        }
    }
}


//public class ClaimsTransformation : IClaimsTransformation
//{
//    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
//    {
//        var identity = new ClaimsIdentity();
//        try
//        {
//            var roles = JsonSerializer.Deserialize<Realm_access>(principal.Claims.FirstOrDefault(x => x.Type == "realm_access")!.Value);
//            if (roles!.Roles.Contains("admin"))
//            {
//                identity.AddClaim(new Claim(ClaimTypes.Role, "Admin"));
//            }
//            principal.AddIdentity(identity);
//        }
//        catch
//        {

//        }
//        return Task.FromResult(principal);
//    }

//    class Realm_access
//    {
//        [JsonPropertyName("roles")]
//        public string[] Roles { get; set; }
//    };
//}
public class MyClaimsTransformation : IClaimsTransformation
{
    private readonly IOptionsSnapshot<CommonSettings> _settings;
    private readonly GamePlanDbContext _userDbContext;

    public MyClaimsTransformation(IOptionsSnapshot<CommonSettings> settings, GamePlanDbContext userDbContext)
    {
        _settings = settings;
        _userDbContext = userDbContext;
    }
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        ClaimsIdentity claimsIdentity = new ClaimsIdentity();
        if (!principal.HasClaim(claim => claim.Type == ClaimTypes.Name))
        {
            var name = new[] { "name", "preffered_username", ClaimTypes.Email }
            .Select(x => principal.Claims.FirstOrDefault(xx => xx.Type == x)?.Value)
            .FirstOrDefault(x => null != x);
            if (name != null)
                claimsIdentity.AddClaim(new Claim(ClaimTypes.Name, name));
        }


        if (principal.HasClaim(claim => claim.Type == "email_verified" && bool.Parse(claim.Value) == true))
        {
            var user = _userDbContext.Users
                 .AsNoTracking()
                 .ToArray()
                 .FirstOrDefault(x => principal.HasClaim(claim => claim.Type == ClaimTypes.Email && claim.Value == x.Email));
            if (user is not null)
            {
                claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, "Admin"));
            }
            else
            {
                claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, "User"));
            }

        }



        if (principal.HasClaim(claim => claim.Type == ClaimTypes.Email && _settings.Value.Superadmins?.Contains(claim.Value) == true))
        {
            claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, "Admin"));
            claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, "SAdmin"));
        }

        //else claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, "User"));



        principal.AddIdentity(claimsIdentity);
        return Task.FromResult(principal);
    }


}

public class CustomAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly IOptionsSnapshot<CommonSettings> _settings;

    public CustomAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, ISystemClock clock, IOptionsSnapshot<CommonSettings> settings) : base(options, logger, encoder, clock)
    {
        _settings = settings;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // Custom authentication logic
        // Validate credentials, set claims, and create the ClaimsPrincipal

        var q = Request.Query.Where(x => x.Key == "token").SelectMany(x => x.Value);
        var h = Request.Headers.Where(x => x.Key == "Authorization").SelectMany(x => x.Value);
        var v = q.Concat(h);

        var claims = new List<Claim>();

        if (v.Contains("testToken"))
        {
            claims.Add(new Claim(ClaimTypes.Role, "User"));
            claims.Add(new Claim(ClaimTypes.Name, "Token user"));

        }
        else if (v.Contains("adminToken"))
        {
            //claims.Add(new Claim(ClaimTypes.Role, "User"));
            claims.Add(new Claim(ClaimTypes.Role, "Admin"));
            claims.Add(new Claim(ClaimTypes.Name, "Token admin"));
        }
        ;
        if (claims.Count == 0) return AuthenticateResult.Fail("");
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);

        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return AuthenticateResult.Success(ticket);
    }
}
class CustomAuthorization
{
    public const string Scheme = "CustomScheme";

}


