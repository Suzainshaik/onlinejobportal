using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RecruitmentPortal.Persistence;
using RecruitmentPortal.API.Middleware;
using AutoMapper;
using FluentValidation.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.OpenApi.Models;
using Serilog;
using RecruitmentPortal.API.Profiles;


var builder = WebApplication.CreateBuilder(args);

// Bind to port 8080 for local development
builder.WebHost.UseUrls("http://0.0.0.0:8080");

// Serilog
builder.Host.UseSerilog((ctx, lc) => lc.WriteTo.Console());

builder.Services.AddControllers()
    .AddFluentValidation(cfg => cfg.RegisterValidatorsFromAssemblyContaining<Program>());
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your valid JWT token. Example: Bearer eyJhb..."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var autoMapperConfig = new MapperConfiguration(cfg =>
{
    cfg.AddProfile<MappingProfile>();
});

builder.Services.AddSingleton(autoMapperConfig);
builder.Services.AddSingleton<IMapper>(sp => sp.GetRequiredService<MapperConfiguration>().CreateMapper());

var handlerTypes = typeof(Program).Assembly.GetTypes()
    .Where(t => t.IsClass && !t.IsAbstract && t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>)))
    .ToArray();
builder.Services.AddMediatR(handlerTypes);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
});

builder.Services.AddScoped<RecruitmentPortal.Persistence.Interfaces.IUnitOfWork, RecruitmentPortal.Persistence.UnitOfWork>();
builder.Services.AddScoped<RecruitmentPortal.API.Services.IJobService, RecruitmentPortal.API.Services.JobService>();
builder.Services.AddScoped<RecruitmentPortal.API.Services.IApplicationService, RecruitmentPortal.API.Services.ApplicationService>();
builder.Services.AddScoped<RecruitmentPortal.API.Services.IInterviewService, RecruitmentPortal.API.Services.InterviewService>();
builder.Services.AddScoped<RecruitmentPortal.API.Services.INotificationService, RecruitmentPortal.API.Services.NotificationService>();

var jwtSection = builder.Configuration.GetSection("Jwt");
var key = Encoding.ASCII.GetBytes(jwtSection.GetValue<string>("Key"));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = jwtSection.GetValue<string>("Issuer"),
        ValidateAudience = true,
        ValidAudience = jwtSection.GetValue<string>("Audience"),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// seed data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var seeder = new RecruitmentPortal.Persistence.Data.DataSeeder(services.GetRequiredService<ApplicationDbContext>());
        seeder.SeedAsync().GetAwaiter().GetResult();
    }
    catch (Exception ex)
    {
        Serilog.Log.Error(ex, "An error occurred seeding the DB.");
    }
}

// Enable Swagger UI (unconditional so it's available for local testing)
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "RecruitmentPortal API V1");
});

app.UseForwardedHeaders();
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseMiddleware<AuditMiddleware>();

app.UseRouting();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// Serve static files (for resume downloads)
app.UseStaticFiles();

// Ensure upload folder exists
var uploadPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "uploads", "resumes");
if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

app.MapControllers();

app.Run();
