using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;
using ZoomRock.Api.Helper;
using ZoomRock.Application.Rock.GetDziFile;
using ZoomRock.Application.Rock.GetTile;
using ZoomRock.Application.Rock.ListRocksByWell;
using ZoomRock.Application.Rock.Mark.DeleteMark;
using ZoomRock.Application.Rock.Mark.Detail.AddDetail;
using ZoomRock.Application.Rock.Mark.Detail.DeleteDetail;
using ZoomRock.Application.Rock.Mark.Detail.GetImageDetail;
using ZoomRock.Application.Rock.Mark.Detail.ListDetailsByMark;
using ZoomRock.Application.Rock.Mark.Detail.UpdateDetail;
using ZoomRock.Application.Rock.Mark.SaveMark;
using ZoomRock.Application.Rock.Mark.UpdateMark;
using ZoomRock.Core;
using ZoomRock.Core.Interfaces;
using ZoomRock.CrossCutting.Log;
using ZoomRock.CrossCutting.MessagesManager;
using ZoomRock.Persistance;
using ZoomRock.Persistance.Data;
using ZoomRock.Persistance.Interfaces;

namespace ZoomRock.Api;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // --- Servicios ---
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddDbContext<MyDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        // Scoped services, repos y validators
        builder.Services.AddScoped<IRockRepository, RockRepository>();
        builder.Services.AddScoped<IRockService, RockService>();
        builder.Services.AddScoped<ILogRegister, LogRegister>();
        builder.Services.AddScoped<IValidator<GetDziRequest>, GetDziRequestValidator>();
        builder.Services.AddScoped<IValidator<GetTileRequest>, GetTileRequestValidator>();
        builder.Services.AddScoped<IValidator<ListRocksByWellRequest>, ListRocksByWellRequestValidator>();
        builder.Services.AddScoped<IValidator<SaveMarkRequest>, SaveMarkRequestValidator>();
        builder.Services.AddScoped<IValidator<UpdateMarkRequest>, UpdateMarkRequestValidator>();
        builder.Services.AddScoped<IValidator<DeleteMarkRequest>, DeleteMarkRequestValidator>();
        builder.Services.AddScoped<IValidator<AddDetailToMarkRequest>, AddDetailToMarkRequestValidator>();
        builder.Services.AddScoped<IValidator<UpdateDetailRequest>, UpdateDetailRequestValidator>();
        builder.Services.AddScoped<IValidator<DeleteDetailRequest>, DeleteDetailRequestValidator>();
        builder.Services.AddScoped<IValidator<ListDetailsByMarkRequest>, ListDetailsByMarkRequestValidator>();
        builder.Services.AddScoped<IValidator<GetImageDetailRequest>, GetImageDetailRequestValidator>();

        builder.Services.ConfigureMessageManager();

        // MediatR
        builder.Services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            cfg.RegisterServicesFromAssembly(Assembly.Load("ZoomRock.Application"));
        });

        // AutoMapper
        builder.Services.AddAutoMapper(typeof(AutoMapping));

        // CORS
        var cors = "AllowSpecificOrigins";
        builder.Services.AddCors(setup =>
        {
            setup.AddPolicy(cors, x =>
            {
                x.WithOrigins("http://localhost:3001", "http://localhost:3000", "https://zoom-rock-be.onrender.com")
                 .AllowAnyHeader()
                 .AllowAnyMethod();
            });
        });

        // Swagger
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "ZoomRock", Version = "3.1.0" });
            c.EnableAnnotations();
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            c.IncludeXmlComments(xmlPath);
        });

        var app = builder.Build();

        // --- Middleware ---
        app.UseCors(cors);
        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Rock Zoom");
        });
        app.MapControllers();

        // --- MIGRACIONES + SEEDS ---
        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;

            try
            {
                var context = services.GetRequiredService<MyDbContext>();
                context.Database.Migrate(); // Crea DB si no existe y aplica migraciones

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        app.Run();
    }
}
