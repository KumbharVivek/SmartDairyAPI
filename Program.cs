using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SmartDairy.Context;
using SmartDairy.Interface;
using SmartDairy.Middleware;
using SmartDairy.Models;
using SmartDairy.Repository;
using SmartDairy.Service;
using SmartDairy.Services;
using System.Text;

namespace SmartDairy
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.WebHost.UseUrls(
                Environment.GetEnvironmentVariable("ASPNETCORE_URLS")
                ?? "http://0.0.0.0:10000");

            // Controllers
            builder.Services
                .AddControllers()
                .ConfigureApiBehaviorOptions(options =>
                {
                    options.InvalidModelStateResponseFactory = context =>
                    {
                        return new BadRequestObjectResult(new
                        {
                            Success = false,
                            Message = "Validation Failed",
                            Errors = context.ModelState
                        });
                    };
                });


            builder.Services.AddEndpointsApiExplorer();


            // Database

            builder.Services.AddDbContext<SmartContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("ConStr")));



            // Dependency Injection

            builder.Services.AddScoped<IFarmerRepository, FarmerRepository>();
            builder.Services.AddScoped<IFarmerService, FarmerService>();

            builder.Services.AddScoped<IMilkCollectionRepository, MilkCollectionRepository>();
            builder.Services.AddScoped<IMilkCollectionService, MilkCollectionService>();

            builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
            builder.Services.AddScoped<IPaymentService, PaymentService>();

            builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
            builder.Services.AddScoped<IDashboardService, DashboardService>();

            builder.Services.AddScoped<IReportRepository, ReportRepository>();
            builder.Services.AddScoped<IReportService, ReportService>();


            // Authentication

            builder.Services.AddScoped<IAuthRepository, AuthRepository>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<JwtService>();

            builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();



            // JWT

            builder.Services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],

                        IssuerSigningKey =
                        new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(
                            builder.Configuration["Jwt:Key"]!)),

                        ClockSkew = TimeSpan.Zero
                    };
                });


            builder.Services.AddAuthorization();



            // CORS

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });



            // Swagger

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1",
                new OpenApiInfo
                {
                    Title = "SmartDairy API",
                    Version = "v1",
                    Description = "SmartDairy Management System API"
                });


                options.AddSecurityDefinition("Bearer",
                new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description =
                    "Enter: Bearer {your JWT token}"
                });


                options.AddSecurityRequirement(
                new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference =
                            new OpenApiReference
                            {
                                Type =
                                ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },

                        Array.Empty<string>()
                    }
                });

            });



            var app = builder.Build();

            // Swagger Enable for Render

            app.UseSwagger();
            app.UseSwaggerUI();

            // CORS

            app.UseCors("AllowAll");

            // Exception Middleware

            app.UseMiddleware<ExceptionMiddleware>();

            // Authentication

            app.UseAuthentication();

            app.UseAuthorization();

            // Controllers

            app.UseDefaultFiles();
            app.UseStaticFiles();

            app.MapControllers();



            app.Run();

        }
    }
}

