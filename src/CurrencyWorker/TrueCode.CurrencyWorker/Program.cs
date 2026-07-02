using System.Text;
using Microsoft.EntityFrameworkCore;
using TrueCode.CurrencyWorker;
using TrueCode.CurrencyWorker.Data;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<CurrencyDbContext>(opts =>
    opts.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpClient("currency");
builder.Services.AddScoped<TrueCode.CurrencyWorker.Data.CurrencyRepository>();
builder.Services.AddHostedService<CurrencyWorker>();

var host = builder.Build();
host.Run();
