using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization.Metadata;
using TickeMa.Core.Database;
using TickeMa.Config;

namespace TickeMa
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            //builder.Services.AddControllers()
            //    .AddJsonOptions(opt => 
            //{
            //    opt.JsonSerializerOptions.TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { JsonPolymorphismContract.ConfigureHallElements } };
            //});
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            var connectionString = builder.Configuration.GetConnectionString("DefaultDbConnection");
            builder.Services.AddDbContext<ServerDbContext>(options => options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention());

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
