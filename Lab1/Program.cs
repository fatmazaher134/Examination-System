using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.OpenApi.Models;
using System.Diagnostics;
using Hangfire;
using Hangfire.SqlServer;

namespace ExaminationSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("MyPolicy", builder =>
                {
                    builder.AllowAnyOrigin()  
                           .AllowAnyMethod()  // GET, POST, PUT, DELETE
                           .AllowAnyHeader(); // Authorization, Content-Type
                });
            });
            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Bearer YOUR_TOKEN_HERE"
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

            builder.Services.AddScoped<ICourseRepository, CourseRepository>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<ICourseService, CourseService>();

            builder.Services.AddDbContext<QuizContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("CS"))
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
                .EnableSensitiveDataLogging()
                .LogTo(log => Debug.WriteLine(log), LogLevel.Information)
                .ConfigureWarnings(c => c.Log((RelationalEventId.CommandExecuting, LogLevel.Debug)))
                );

            builder.Services.AddScoped<IInstructorRepository, InstructorRepository>();
            builder.Services.AddScoped<IInstructorService, InstructorService>();

            builder.Services.AddScoped<IExamRepository, ExamRepository>();
            builder.Services.AddScoped<IExamService, ExamService>();

            builder.Services.AddScoped(typeof(GenericRepository<>));
            builder.Services.AddScoped<UserService>();
            builder.Services.AddScoped<RoleFeatureService>();

            //builder.Services.AddHostedService<MyBackgroundService>();
            //builder.Services.AddSingleton<MyBackgroundService>();


            var ConnectionString = builder.Configuration.GetConnectionString("CS");

            builder.Services.AddHangfire(config =>
            {
                config.UseSqlServerStorage(ConnectionString);
            });

            builder.Services.AddHangfireServer();




            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["JWT:Issuer"],
                    ValidAudience = builder.Configuration["JWT:Audience"],
                    IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                        System.Text.Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]))
                };
            });

            builder.Services.AddAutoMapper(typeof(Program).Assembly);

            builder.Services.AddMemoryCache();
            builder.Services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = "redis-15362.c266.us-east-1-3.ec2.cloud.redislabs.com:15362, Password=kACwcVLJdMPBKQrFUb8JiGgQsSKNU1wx"; 
                options.InstanceName = "ExamSys_";
            });

            var app = builder.Build();

            //var jobScheduler = app.Services.GetRequiredService<MyBackgroundService>();
            //jobScheduler.RecuringJob(() =>
            //    Task.Run(() => Debug.WriteLine($"[Job] Generating global daily report at {DateTime.Now}")));


            
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHangfireDashboard("/hangfire");

            RecurringJob.AddOrUpdate("global-daily-report",
                             () => Debug.WriteLine($" [Job] Generating global daily report at {DateTime.Now}"),
                             Cron.Minutely());

            app.UseHttpsRedirection();


            app.Use(async (context, next) =>
            {
                await next(); 

                if (context.Response.StatusCode == 401)
                {
                    context.Response.ContentType = "application/json";
                    var response = new { IsSuccess = false, Message = "(Unauthorized) you must login first" };
                    await context.Response.WriteAsJsonAsync(response);
                }
                else if (context.Response.StatusCode == 403)
                {
                    context.Response.ContentType = "application/json";
                    var response = new { IsSuccess = false, Message = "(Forbidden) You do not have permission to access this feature." };
                    await context.Response.WriteAsJsonAsync(response);
                }
            });


            app.UseCors("MyPolicy");
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers(); 


            app.Run();
        }
    }
}
