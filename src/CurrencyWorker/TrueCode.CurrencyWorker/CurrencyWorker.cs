using System.Xml.Linq;
using TrueCode.CurrencyWorker.Data;
using TrueCode.Shared.Entities;

namespace TrueCode.CurrencyWorker;

internal sealed class CurrencyWorker(
    IServiceProvider services,
    IHttpClientFactory httpClientFactory,
    ILogger<CurrencyWorker> logger) : BackgroundService
{
    private const string FeedUrl = "http://www.cbr.ru/scripts/XML_daily.asp";
    private static readonly TimeSpan Interval = TimeSpan.FromHours(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await FetchAndUpsertAsync(stoppingToken);
            await Task.Delay(Interval, stoppingToken);
        }
    }

    private async Task FetchAndUpsertAsync(CancellationToken ct)
    {
        try
        {
            var client = httpClientFactory.CreateClient("currency");
            using var response = await client.GetAsync(FeedUrl, HttpCompletionOption.ResponseHeadersRead, ct);
            response.EnsureSuccessStatusCode();
            using var stream = await response.Content.ReadAsStreamAsync(ct);
            var currencies = ParseXml(stream);

            using var scope = services.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<CurrencyRepository>();
            await repository.UpsertAsync(currencies, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Failed to fetch or upsert currencies.");
        }
    }

    private static List<Currency> ParseXml(Stream xml)
    {
        var doc = XDocument.Load(xml);
        return doc.Root!
            .Elements("Valute")
            .Select(v => new Currency
            {
                Name = (string)v.Element("Name")!,
                Rate = ParseRate((string)v.Element("Value")!, (string)v.Element("Nominal")!)
            })
            .ToList();
    }

    private static decimal ParseRate(string value, string nominal)
    {
        var rate = decimal.Parse(value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
        var nom = decimal.Parse(nominal, System.Globalization.CultureInfo.InvariantCulture);
        return nom == 0 ? 0 : rate / nom;
    }
}
