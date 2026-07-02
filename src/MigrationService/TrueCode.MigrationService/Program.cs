using Microsoft.EntityFrameworkCore;
using TrueCode.MigrationService;
using TrueCode.MigrationService.Data;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<MigrationDbContext>(opts =>
    opts.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHostedService<MigrationWorker>();

var host = builder.Build();
host.Run();
