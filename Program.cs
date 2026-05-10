using System;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using CodeFirstEFcore.Data;
using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Azure.Identity;

var builder = Host.CreateDefaultBuilder(args)
	.ConfigureAppConfiguration((hostingContext, config) =>
	{
		config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
			  .AddEnvironmentVariables();

		var keyVaultUri = config.Build().GetValue<string>("KeyVault:VaultUri");
		if (!string.IsNullOrWhiteSpace(keyVaultUri))
		{
			config.AddAzureKeyVault(new Uri(keyVaultUri), new DefaultAzureCredential());
		}
	})
	.ConfigureServices((context, services) =>
	{
		var connection = context.Configuration.GetConnectionString("DefaultConnection")
		                 ?? Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");

		if (string.IsNullOrWhiteSpace(connection))
		{
			// Fallback to a developer LocalDB connection to make running locally easier.
			connection = "Server=(localdb)\\mssqllocaldb;Database=CodeFirstEfCoreDb;Trusted_Connection=True;MultipleActiveResultSets=true";
		}

		services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connection));
		services.AddTransient<Seeder>();
	});

using var host = builder.Build();
using var scope = host.Services.CreateScope();

var services = scope.ServiceProvider;
var db = services.GetRequiredService<AppDbContext>();

db.Database.Migrate();

var seeder = services.GetRequiredService<Seeder>();
await seeder.SeedAsync();

Console.WriteLine($"Books in database: {db.Books.Count()}");

