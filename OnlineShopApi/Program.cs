using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson.IO;
using OnlineShopApi.Application.Extensions;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.ProductServices.Commonds.Create;
using OnlineShopApi.Application.Services.ProductServices.Queries.RaedAll;
using OnlineShopApi.Common.DateTimes;
using OnlineShopApi.Common.Upload;
using OnlineShopApi.Persistence.Contexts;
using System.Text;
try
{


    var builder = WebApplication.CreateBuilder(args);

    builder.Services.Configure<FormOptions>(options =>
    {
        options.MultipartBodyLengthLimit = 104857600; // 100 مگابایت
    });

    builder.WebHost.ConfigureKestrel(options =>
    {
        options.Limits.MaxRequestBodySize = 104857600; // 100 مگابایت
    });

    builder.Services.AddEndpointsApiExplorer();

    builder.Services.AddSwaggerGen(options =>
    {
        options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Description = "Hiiiii"
        });

        options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
        });
    });

    builder.Services.Configure<FileConfiguration>(d =>
    {
        d.Root = builder.Environment.WebRootPath;
    });

    builder.Services.AddControllers();

    builder.Services.AddOpenApi();

    builder.Services.AddDbContext<MainContext>(option =>
    {
        option.UseSqlServer(builder.Configuration.GetConnectionString("MainConnectionString"));
    });

    var mongoConnectionString = builder.Configuration.GetConnectionString("MongoConnectionString");
    var mongoDatabaseName = builder.Configuration["MongoDbSettings:DatabaseName"];

    builder.Services.AddDbContext<MongoDbContext>(options =>
        options.UseMongoDB(mongoConnectionString, mongoDatabaseName));

    builder.Services.AddMemoryCache();

    builder.Services.AddApplicationServices();

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });

    var jwtSettings = builder.Configuration.GetSection("Jwt");
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidateAudience = true,
                ValidAudience = jwtSettings["Audience"],
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]))
            };
        });

    var app = builder.Build();

    DbInitializer.Seed(app.Services);

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        //app.MapOpenApi();
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.MapGet("/", context =>
    {
        context.Response.Redirect("/swagger");
        return Task.CompletedTask;
    });

    app.UseCors("AllowAll");

    //app.UseHttpsRedirection();

    app.UseStaticFiles();

    app.UseAuthentication();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    var logPath = Path.Combine(AppContext.BaseDirectory, "startup-error.log");
    File.WriteAllText(logPath, $"{DateTime.Now}\n{ex.Message}\n{ex.StackTrace}");
}