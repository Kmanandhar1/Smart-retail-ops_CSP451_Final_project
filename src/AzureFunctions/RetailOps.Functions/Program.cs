using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RetailOps.Functions.Data;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices((context, services) =>
    {
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();

        // Add Entity Framework - FIXED VERSION
        var connectionString = context.Configuration.GetValue<string>("ConnectionStrings:DefaultConnection");
        services.AddDbContext<RetailOpsContext>(options =>
            options.UseSqlServer(connectionString));
    })
    .Build();

host.Run();