
using Sem3Exam_REST.Services;
using Sem3Exam_REST.Models;
namespace Sem3Exam_REST
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            PowerPriceRepo repo = new();
            PowerPrice[] result = repo.GetFromApi().Result;
            Console.WriteLine(result[0].DayAheadPriceDKK);
            result = repo.Read(DateTime.Today,PriceArea.DK1).ToArray();
            Console.WriteLine(result.Length);
            //Console.WriteLine($"price in dkk is {result[0].DayAheadPriceDKK} price area is {result[0].PriceArea}");
            app.Run();
        }
    }
}
