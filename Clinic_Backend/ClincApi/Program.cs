using System.Text;
using ClincApi.Services;
using ClincApi.Authorization;
using Microsoft.AspNetCore.Authorization;
using ClincApi.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>() ?? new JwtSettings();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddSingleton<IAuthorizationHandler, PatientOwnerOrAdminHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, AppointmentOwnerOrAdminOrDoctorHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, MedicalRecordOwnerOrAdminOrDoctorHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, PrescriptionOwnerOrAdminOrDoctorHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, PaymentOwnerOrAdminHandler>();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AppPolicies.AdminOnly, policy =>
        policy.RequireRole(AppRoles.Admin));

    options.AddPolicy(AppPolicies.AdminOrDoctor, policy =>
        policy.RequireRole(AppRoles.Admin, AppRoles.Doctor));

    options.AddPolicy(AppPolicies.AuthenticatedOnly, policy =>
        policy.RequireAuthenticatedUser());

    options.AddPolicy(AppPolicies.PatientOwnerOrAdmin, policy =>
        policy.Requirements.Add(new PatientOwnerOrAdminRequirement()));

    options.AddPolicy(AppPolicies.PatientOwnerOrAdminOrDoctor, policy =>
        policy.Requirements.Add(new PatientOwnerOrAdminRequirement(allowDoctor: true)));

    options.AddPolicy(AppPolicies.AppointmentOwnerOrAdminOrDoctor, policy =>
        policy.Requirements.Add(new AppointmentOwnerOrAdminOrDoctorRequirement()));

    options.AddPolicy(AppPolicies.MedicalRecordOwnerOrAdminOrDoctor, policy =>
        policy.Requirements.Add(new MedicalRecordOwnerOrAdminOrDoctorRequirement()));

    options.AddPolicy(AppPolicies.PrescriptionOwnerOrAdminOrDoctor, policy =>
        policy.Requirements.Add(new PrescriptionOwnerOrAdminOrDoctorRequirement()));

    options.AddPolicy(AppPolicies.PaymentOwnerOrAdmin, policy =>
        policy.Requirements.Add(new PaymentOwnerOrAdminRequirement()));
});

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Clinc API", Version = "v1" });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT token only. Example: eyJhbGciOiJIUzI1NiIs..."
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
            Array.Empty<string>()
        }
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("ClincApiCorsPolicy", policy =>
    {
        policy
            .WithOrigins(
                "https://localhost:7175",
                "http://localhost:5056",
                "http://localhost:5173"
                
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("ClincApiCorsPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
