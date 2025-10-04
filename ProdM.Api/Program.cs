using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ProdM.Api.Auth;
using ProdM.Database;
using ProdM.Database.Repository;
using ProdM.Database.Service;
using ProdM.Domain.Entity.Device;
using ProdM.Domain.Interface;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();
builder.Services.AddControllers();
builder.Services.AddMemoryCache();

Configuration.Initialize(builder.Configuration);
// Registrar todos os repositórios necessários
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<AccountRepository>();
builder.Services.AddScoped<DeviceRepository>();
builder.Services.AddScoped<ProtocolRepository>();
builder.Services.AddScoped<DeviceMessageRepository>();
builder.Services.AddScoped<DeviceTelemetryRepository>();
builder.Services.AddScoped<DashboardRepository>();

// Registrar interfaces para BaseController
builder.Services.AddScoped<IBaseRepository<Device>, DeviceRepository>();
builder.Services.AddScoped<IBaseRepository<Protocol>, ProtocolRepository>();

builder.Services.AddHttpClient();

AuthConfigModel authConfigModel = AuthConfig.getAuthConfig();
var key = Encoding.ASCII.GetBytes(authConfigModel.Secret);

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});
;

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseCors(x => x
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader());

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();