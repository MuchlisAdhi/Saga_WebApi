using Microsoft.OpenApi.Models;
using Saga.DomainShared.Interfaces;
using Saga.Persistence;
using Saga.WebApi.Infrastructures.Services;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Saga.WebApi;
using Saga.DomainShared.Models;
using Saga.WebApi.Infrastructures.Models;
using Microsoft.Extensions.Configuration;
using Saga.WebApi.Infrastructures.Middlewares;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using SidoAgung.WebApi.Hubs;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

//builder.WebHost.UseUrls("http://0.0.0.0:5130", "https://0.0.0.0:7242", "http://192.168.1.11:5130", "https://192.168.1.11:7242");
builder.WebHost.UseUrls("http://0.0.0.0:7242");

// Configure for IIS hosting
if (!builder.Environment.IsDevelopment())
{
    builder.WebHost.UseIISIntegration();
}

builder.Services.Configure<AssetConfigModel>(builder.Configuration.GetSection("AssetConfig"));
builder.Services.Configure<JwtConfig>(builder.Configuration.GetSection(nameof(JwtConfig)));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        JwtConfig jwtConfig = builder.Configuration.GetSection(nameof(JwtConfig)).Get<JwtConfig>();

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtConfig.Issuer,
            ValidAudience = jwtConfig.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration[jwtConfig.Key])),
            ClockSkew = TimeSpan.Zero
        };
        //options.MapInboundClaims = false;
    });
builder.Services.Configure<IdentityOptions>(options =>
     options.ClaimsIdentity.UserIdClaimType = ClaimTypes.NameIdentifier
);

//builder.Services.AddAuthentication(options =>
//{
//    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//})
//.AddJwtBearer(options =>
//{
//    JwtConfig jwtConfig = builder.Configuration.GetSection(nameof(JwtConfig)).Get<JwtConfig>();

//    options.RequireHttpsMetadata = false;
//    options.SaveToken = true;
//    options.TokenValidationParameters = new TokenValidationParameters
//    {
//        ValidateIssuerSigningKey = true,
//        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig.Key)),
//        ValidateIssuer = true,
//        ValidateAudience = true,
//        ValidIssuer = jwtConfig.Issuer,
//        ValidAudience = jwtConfig.Audience,
//        ClockSkew = TimeSpan.Zero
//    };
//});

builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "WEB API SAGA",
        Version = "v1",
        Description = "API untuk aplikasi Mobile SAGA",
        License = new OpenApiLicense
        {
            Name = "SAGA WEB",
            Url = new Uri("http://portal.sidoagunggroup.com/")
        }
    });

    // Define the OAuth2.0 scheme that's in use (i.e., Implicit Flow)
    //c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    //{
    //    Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
    //    Name = "Authorization",
    //    In = ParameterLocation.Header,
    //    Type = SecuritySchemeType.ApiKey,
    //    Scheme = "Bearer"
    //});

    //c.AddSecurityRequirement(new OpenApiSecurityRequirement()
    //{
    //    {
    //        new OpenApiSecurityScheme
    //        {
    //            Reference = new OpenApiReference
    //            {
    //                Type = ReferenceType.SecurityScheme,
    //                Id = "Bearer"
    //            },
    //            Scheme = "oauth2",
    //            Name = "Bearer",
    //            In = ParameterLocation.Header,
    //        },
    //        new List<string>()
    //    }
    //});
});


builder.Services.AddPersistence(
    builder.Configuration
);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});



//CustomeService
builder.Services.AddConfigureService(builder.Configuration);
builder.Services.AddSignalR(hubOptions => {
    hubOptions.EnableDetailedErrors = true;
    hubOptions.ClientTimeoutInterval = TimeSpan.FromMinutes(2);
    hubOptions.KeepAliveInterval = TimeSpan.FromSeconds(15);
    // Add this line to handle transport fallback
    hubOptions.MaximumReceiveMessageSize = 102400; // 100 KB
});
builder.Services.AddSession();

builder.Services.Configure<KestrelServerOptions>(options =>
{
    options.ConfigureHttpsDefaults(adapterOptions =>
    {
        adapterOptions.OnAuthenticate = (context, sslOptions) => {
            // Allow TLS 1.2 and 1.3 only
            sslOptions.EnabledSslProtocols = System.Security.Authentication.SslProtocols.Tls12 | System.Security.Authentication.SslProtocols.Tls13;
        };
    });
});

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI();
//}

app.UseWebSockets();

// Setelah app.UseAuthentication();
app.UseCors("AllowAll");

//Middleware
//app.UseHttpsRedirection();

JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
app.UseAuthentication();

app.UseAuthorization();


app.UseSession();

app.MapControllers();
//app.MapHub<GpsHub>("/gpsHub");
//app.MapHub<ChatHub>("/chatHub");
app.MapHub<GpsHub>("/gpsHub", options =>
{
    options.Transports = HttpTransportType.WebSockets | HttpTransportType.LongPolling | HttpTransportType.ServerSentEvents;
    options.WebSockets.CloseTimeout = TimeSpan.FromSeconds(30);
    options.LongPolling.PollTimeout = TimeSpan.FromSeconds(90);
});

app.MapHub<ChatHub>("/chatHub", options =>
{
    options.Transports = HttpTransportType.WebSockets | HttpTransportType.LongPolling | HttpTransportType.ServerSentEvents;
    options.WebSockets.CloseTimeout = TimeSpan.FromSeconds(30);
    options.LongPolling.PollTimeout = TimeSpan.FromSeconds(90);
});

app.Run();
