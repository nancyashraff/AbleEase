using AbleEaseCore.IServices;
using AbleEaseCore.Services;
using AbleEaseDomain.Enums;
using AbleEaseDomain.IRepositeries;
using AbleEaseInfrastructure.Data;
using AbleEaseInfrastructure.Identity;
using AbleEaseInfrastructure.Repositeries;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();


// Register your cleanup service
builder.Services.AddScoped<IProgramCleanupService, ProgramCleanupService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddSwaggerGen(o =>
{
    // API Info
    o.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Abozeid",
        Description = "Backend meya meya",
        Contact = new OpenApiContact
        {
            Name = "Ahmed Abozeid",
            Email = "mido200599m@gmail.com",
        }
    });

    // JWT Bearer security definition
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token here. Example: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
    });

    // Apply JWT security globally
    o.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "Bearer",
                Name = "Authorization",
                In = ParameterLocation.Header,
            },
            new List<string>()
        }
    });

  
});

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 50 * 1024 * 1024; // 50 MB
});









builder.Services.AddDbContext<AbleEaseDbContext>(options =>

options.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConnection"]));
builder.Services.AddScoped<IOrganizationService, OrganizationService>();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IDisabilityService, DisabilityService>();

builder.Services.AddScoped<IPatientDisabilityService, PatientDisabilityService>();
builder.Services.AddScoped<IProgramService, ProgramService>();
builder.Services.AddScoped<IPatientWorkService, PatientWorkService>();
builder.Services.AddScoped<ITherapyService, TherapyService>();
builder.Services.AddScoped<ICenterService, CenterService>();


builder.Services.AddScoped<IFinancialAidService, FinancialAidService>();
builder.Services.AddScoped<IRelativeService, RelativeService>();
builder.Services.AddScoped<IMedicalInfoService, MedicalInfoService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IImageService, ImageService>();
builder.Services.AddScoped<IManagerialReportService, ManagerialReportService>();
builder.Services.AddScoped<IDetailedReportService, DetailedReportService>();




builder.Services.AddScoped<IPatientDisabilityService, PatientDisabilityService>();

builder.Services.AddScoped<IAssessmentService, AssessmentService>();
builder.Services.AddScoped<ICaregiverService, CaregiverService>();

builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IMessageService, MessageService>();


// Register the background worker
builder.Services.AddHostedService<ExpiredProgramCleanupWorker>();


builder.Services.AddDefaultIdentity<ApplicationUser>(options =>

{
    options.SignIn.RequireConfirmedEmail = false;
    options.Tokens.EmailConfirmationTokenProvider = TokenOptions.DefaultProvider;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireDigit = true;
    options.Password.RequiredUniqueChars = 1;
    options.Password.RequiredLength = 8;



}
).AddRoles<IdentityRole>().AddEntityFrameworkStores<AbleEaseDbContext>();

builder.Services.AddAuthentication(options =>


{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
    {
        ValidateAudience = true,
        ValidateIssuer = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        RequireExpirationTime = true,
        ValidAudience = builder.Configuration["JWT:Audience"],
        ValidIssuer = builder.Configuration["JWT:Issuer"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:SecretKey"]!)),
        RoleClaimType = ClaimTypes.Role,
        ClockSkew = TimeSpan.Zero


    };


});



builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .WithOrigins("http://localhost:5175")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});



Log.Logger = new LoggerConfiguration()

    .WriteTo.Console()
    .WriteTo.File("logs/log-1", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();
Log.Logger.Information("Application is building...........");

var app = builder.Build();

try
{
    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }
    app.UseCors();
  
    app.UseSerilogRequestLogging();


    app.UseStaticFiles();



    app.UseHttpsRedirection();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();
    Log.Logger.Information("Application is Running...........");
    using var scope = app.Services.CreateScope();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    var adminExists = await userManager.Users.AnyAsync(u => u.UserRole == UserRole.Admin);
    if (!adminExists)
    {
        var adminUser = new ApplicationUser
        {
            UserName = "admin",
            Email = "admin@example.com",
            Name = "Administrator",
            UserRole = UserRole.Admin,
            EmailConfirmed = true
        };
        await userManager.CreateAsync(adminUser, "AdminPassword123!");
    }



    app.Run();
}
catch (Exception ex)
{
    Log.Logger.Error($"error occured {ex.Message}");


}
finally
{
    Log.CloseAndFlush();
}
