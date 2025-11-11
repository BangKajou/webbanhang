
using webbanhang.Services;
using webbanhang.MapReduce;

namespace webbanhang
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// Add services to the container.
			builder.Services.AddControllers();
			
			// Add MongoDB Service
			builder.Services.AddSingleton<MongoDBService>();
			
			// Add CSV Service
			builder.Services.AddSingleton<CSVService>();
			
			// Add Job Tracker
			builder.Services.AddSingleton<JobTracker>();
			
			// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
			builder.Services.AddEndpointsApiExplorer();
			builder.Services.AddSwaggerGen();

			// Add CORS
			builder.Services.AddCors(options =>
			{
				options.AddPolicy("AllowAll", policy =>
				{
					policy.AllowAnyOrigin()
						  .AllowAnyMethod()
						  .AllowAnyHeader();
				});
			});

			var app = builder.Build();

			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
			{
				app.UseSwagger();
				app.UseSwaggerUI();
			}

			app.UseHttpsRedirection();

			// Enable static files (must be before UseRouting)
			app.UseStaticFiles();

			app.UseCors("AllowAll");

			app.UseAuthorization();

			app.MapControllers();

			// Default route to index.html (for SPA routing)
			// This will serve index.html for any route that doesn't match a controller or static file
			app.MapFallbackToFile("/index.html");

			app.Run();
		}
	}
}
