using Hangfire;

namespace szerverHF04.Enpoint
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddSignalR()
                 .AddHubOptions<ImageHub>(options =>
                 {
                     options.MaximumReceiveMessageSize = 10 * 1024 * 1024; // 10 MB
                 });

            builder.Services.AddHangfire(config =>
                    config.UseSqlServerStorage("Server=(localdb)\\MSSQLLocalDB;Database=szerverHF04Hangfire;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"));
            builder.Services.AddHangfireServer();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseRouting();
            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.UseHangfireDashboard();

            app.MapControllers();
            app.MapHub<ImageHub>("/imageHub");

            app.Run();
        }
    }
}
