using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Revizor_Service.Application.Handler;
using Revizor_Service.Application.Interface;
using Revizor_Service.Infrastructure.Database;
using Revizor_Service.Infrastructure.Database.Repository;
using Revizor_Service.Infrastructure.ExportPlan;
using Revizor_Service.Infrastructure.ReportDocument;
using Revizor_Service.Infrastructure.Security;
using Revizor_Service.Services;

namespace Revizor_Service.API.Extension;

public static class ServicesBuilder
{
    public static void RegisterServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddOpenApi();

        builder.Services.AddDbContext<AppDbContext>(opt => opt.UseNpgsql(builder.Configuration.GetConnectionString("revizor")));
        builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
        builder.Services.AddScoped<IReportService, ExcelReportsServices>();
        builder.Services.AddScoped<FacilityHandler>();
        builder.Services.AddScoped<PlanAssigmentHandler>();
        builder.Services.AddScoped<PlanHandler>();
        builder.Services.AddScoped<RecordHandler>();
        builder.Services.AddScoped<ReportHandler>();
        builder.Services.AddScoped<RoleHandler>();
        builder.Services.AddScoped<SecurityHandler>();
        builder.Services.AddScoped<UserHandler>();
        builder.Services.AddScoped<IFacilityRepository, FacilityRepository>();
        builder.Services.AddScoped<IPlanAssigmentRepoitory, PlanAssignmentsRepository>();
        builder.Services.AddScoped<IPlanRepoitory, PlanRepository>();
        builder.Services.AddScoped<IRecordRepoitory, RecordRepository>();
        builder.Services.AddScoped<IReportRepoitory, ReportRepository>();
        builder.Services.AddScoped<IRoleRepoitory, RoleRepository>();
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
        builder.Services.AddScoped<IJwtProvider, JWT>();
        builder.Services.AddScoped<IRefreshTokenProvider, RefreshToken>();
        builder.Services.AddScoped<IPlanExportService, PlanExportService>();

        builder.Services.AddSwaggerGen(opt =>
        {
            opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authoriation",
                Description = "JWT",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = JwtBearerDefaults.AuthenticationScheme,
                BearerFormat = "JWT"
            });
            opt.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
            });
        });
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(opt =>
        {
            opt.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuer = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["JWT:Issuer"],
                ValidAudience = builder.Configuration["JWT:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!)),
                ClockSkew = TimeSpan.Zero
            };
        });
        builder.Services.AddAuthorizationBuilder()
            .AddPolicy("admin", p => p.RequireRole("admin"))
            .AddPolicy("revizor", p => p.RequireRole("revizor"));


        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", policy =>
            {
                policy.WithOrigins("http://localhost:5173")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials()
                    .WithExposedHeaders("Content-Disposition");
            });
        });
        builder.Services.AddValidation();
    }
}
