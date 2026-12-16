using Npgsql;
using ProductSearchService.src.Repository;
using ProductSearchService.src.Services;

namespace ProductSearchService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddNpgsqlDataSource(builder.Configuration.GetConnectionString("Default")!);

            builder.Services.AddScoped<SearchService>();
            builder.Services.AddScoped<SearchRepository>();

            builder.Services.AddOpenApi();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
