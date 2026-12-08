using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OnlineElectronicsStore.Exchange.Application;
using OnlineElectronicsStore.Exchange.Domain;
using OnlineElectronicsStore.Platform;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Exchange.Infrastructure;

internal sealed class CbrRateSource(HttpClient http, IClock clock) : IRateSource
{
    internal const string Url = "https://www.cbr-xml-daily.ru/daily_json.js";

    public async Task<IReadOnlyList<CurrencyRate>> FetchAsync(CancellationToken token)
        => Parse(await http.GetStringAsync(Url, token), clock.Now);

    internal static IReadOnlyList<CurrencyRate> Parse(string json, DateTimeOffset fetchedAt)
    {
        var document = JsonConvert.DeserializeObject<DailyRates>(json, new UnitRateConverter());
        if (document is null || document.Date == default || document.Valute is null)
            throw new JsonSerializationException("Ответ не содержит дату и курсы.");

        var date = DateOnly.FromDateTime(document.Date.DateTime);
        var rates = new List<CurrencyRate> { new(Currency.Rub, 1, date, true, fetchedAt) };
        foreach (var currency in Enum.GetValues<Currency>().Where(c => c != Currency.Rub))
        {
            if (!document.Valute.TryGetValue(currency.ToString().ToUpperInvariant(), out var quote) || quote is null)
                throw new JsonSerializationException($"Для {currency} нет курса.");

            rates.Add(new CurrencyRate(currency, quote.Value, date, true, fetchedAt));
        }
        return rates;
    }

    private sealed record DailyRates(DateTimeOffset Date, Dictionary<string, UnitRate?>? Valute);
    private sealed record UnitRate(decimal Value);

    private sealed class UnitRateConverter : JsonConverter<UnitRate>
    {
        public override bool CanWrite => false;

        public override UnitRate ReadJson(JsonReader reader, Type objectType, UnitRate? existingValue,
            bool hasExistingValue, JsonSerializer serializer)
        {
            var data = JObject.Load(reader);
            var nominal = data.Value<int?>("Nominal");
            var value = data.Value<decimal?>("Value");
            if (nominal is not > 0 || value is not > 0)
                throw new JsonSerializationException("Некорректный курс или номинал.");
            return new UnitRate(value.Value / nominal.Value);
        }

        public override void WriteJson(JsonWriter writer, UnitRate? value, JsonSerializer serializer)
            => throw new NotSupportedException();
    }
}
