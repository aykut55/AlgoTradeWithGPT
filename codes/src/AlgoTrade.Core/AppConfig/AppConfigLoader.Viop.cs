using AlgoTrade.Core.Trading.Traders;
using System.Text.Json;

namespace AlgoTrade.Core.Configuration;

public static partial class AppConfigLoader
{
    private sealed class MarketSettings(string family)
    {
        private readonly Dictionary<string, JsonElement> _defaults = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _indexUnderlyings = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> _markets = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, (string Symbols, JsonElement Values)> _overrides = new(StringComparer.OrdinalIgnoreCase);

        // Spot semboller ve VİOP pay/endeks serileri tam adla eşleşir.
        private static string MatchKey(string market, string symbol) =>
            market is "ViopMetal" or "ViopParite" ? Underlying(symbol) : AppSettings.SymbolKey(symbol);

        // Aynı sembol başka bir piyasada yalnızca açık MarketId seçimiyle kullanılabilir.
        internal string MappedMarket(string key)
        {
            string market = _markets.GetValueOrDefault(key, "");
            if (_overrides.TryGetValue(key, out var group) &&
                group.Values.TryGetProperty("AutoSelect", out var autoSelect) && !autoSelect.GetBoolean())
                market = "";

            return market;
        }

        private static string Underlying(string symbol)
        {
            string key = AppSettings.SymbolKey(symbol).ToUpperInvariant();
            if (key.StartsWith("VIP-", StringComparison.Ordinal))
                key = key[4..];
            if (key.EndsWith("-T", StringComparison.Ordinal))
                key = key[..^2];
            if (key.StartsWith("F_", StringComparison.Ordinal))
            {
                key = key[2..];
                if (key.Length > 4 && key[^4..].All(char.IsAsciiDigit))
                    key = key[..^4];
            }
            return key;
        }

        internal string Resolve(string symbol, Func<string, bool> isStock)
        {
            string fullName = AppSettings.SymbolKey(symbol);
            string key = Underlying(symbol);
            if (!_markets.TryGetValue(fullName, out var market) &&
                (!_markets.TryGetValue(key, out market) || market == "ViopEndex"))
            {
                // Dayanak yalnızca piyasayı belirler. Özel değerler için tam seri adı gerekir.
                if (_indexUnderlyings.Contains(key))
                    market = "ViopEndex";
                else if (isStock(key))
                    market = "ViopHisse";
                else
                    throw new InvalidDataException($"Unknown VIOP symbol '{symbol}'. Check Viop Overrides[].Symbols in MarketConfig.json.");
            }
            return market;
        }

        private void Register(string symbol, string market)
        {
            if (symbol.Length == 0 || (_markets.TryGetValue(symbol, out var existing) && existing != market))
                throw new InvalidDataException($"Invalid or ambiguous {family} symbol '{symbol}' in {market}.");
            _markets[symbol] = market;
            if (market == "ViopEndex")
                _indexUnderlyings.Add(Underlying(symbol));
        }

        internal void Add(string market, JsonElement item)
        {
            bool known = family switch
            {
                "Viop" => market is "ViopEndex" or "ViopHisse" or "ViopMetal" or "ViopParite",
                "Bist" => market is "BistEndeks" or "BistHisse" or "BistMetal" or "BistParite",
                "Fx" => market is "FxEndex" or "FxHisse" or "FxMetal" or "FxParite" or "FxCrypto",
                "Crypto" => market == "Crypto",
                "Opsiyon" => market is "OpsiyonEndex" or "OpsiyonHisse" or "OpsiyonMetal" or "OpsiyonParite",
                "Varant" => market is "VarantEndex" or "VarantHisse" or "VarantMetal" or "VarantParite",
                _ => false
            };
            if (!known ||
                item.ValueKind != JsonValueKind.Object || !item.TryGetProperty("Default", out var defaults) ||
                defaults.ValueKind != JsonValueKind.Object || !_defaults.TryAdd(market, defaults.Clone()))
                throw new InvalidDataException($"Invalid or duplicate {family}.{market}.Default.");
            var unit = new TradeParams { MarketType = market }.Unit;
            Validate(defaults, market, unit);
            if (item.TryGetProperty("Overrides", out var overrides))
            {
                foreach (var group in overrides.EnumerateArray())
                {
                    if (group.ValueKind != JsonValueKind.Object || !group.TryGetProperty("Symbols", out var symbols) ||
                        symbols.ValueKind != JsonValueKind.Array || symbols.GetArrayLength() == 0 ||
                        symbols.EnumerateArray().Any(s => s.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(s.GetString())))
                        throw new InvalidDataException($"Expected a non-empty Symbols list in {market}.Overrides.");

                    var entries = symbols.EnumerateArray().Select(s => s.GetString()!.Trim()).ToArray();
                    string label = string.Join(", ", entries);
                    var values = Overlay(defaults, group);
                    Validate(values, $"{market}.Overrides[{label}]", unit);
                    foreach (string symbol in entries)
                    {
                        string key = MatchKey(market, symbol);
                        Register(key, market);
                        if (!_overrides.TryAdd(key, (label, values)))
                            throw new InvalidDataException($"Duplicate override for '{key}' in {market}: [{_overrides[key].Symbols}] and [{label}].");
                    }
                }
            }
        }

        private void Validate(JsonElement values, string context, TradeUnit unit)
        {
            string count = $"{unit}Count";
            string fee = $"CommissionPer{unit}";
            string[] fields = unit switch
            {
                TradeUnit.Share => [count, fee],
                TradeUnit.Lot => [count, "ContractMultiplier", fee, "LotStep", "CommissionRate"],
                _ => [count, "ContractMultiplier", fee]
            };
            if (unit == TradeUnit.Lot)
                Required(values, "Currency");
            foreach (string field in fields)
            {
                if (!values.TryGetProperty(field, out var value) || value.ValueKind != JsonValueKind.Number ||
                    !value.TryGetDouble(out double number) || !double.IsFinite(number) || number < 0 ||
                    (field != fee && field != "CommissionRate" && number == 0) ||
                    (field == "CommissionRate" && number >= 1) || (unit != TradeUnit.Lot && field == count && number != Math.Truncate(number)))
                    throw new InvalidDataException($"Invalid {family}.{context}.{field}.");
            }
        }

        internal string Apply(string market, string symbol, TradeParams parameters, JsonElement args)
        {
            string key = MatchKey(market, symbol);
            var values = _defaults[market];
            string source = "Default";
            if (_markets.TryGetValue(key, out var mapped) && mapped == market &&
                _overrides.TryGetValue(key, out var group))
            {
                values = group.Values;
                source = group.Symbols;
            }
            values = Overlay(values, args);
            var unit = parameters.Unit;
            Validate(values, market, unit);
            double count = values.GetProperty($"{unit}Count").GetDouble();
            switch (unit)
            {
                case TradeUnit.Share: parameters.ShareCount = count; break;
                case TradeUnit.Contract: parameters.ContractCount = count; break;
                case TradeUnit.Lot: parameters.LotCount = count; break;
            }
            parameters.ContractMultiplier = unit == TradeUnit.Share ? 1 : values.GetProperty("ContractMultiplier").GetDouble();
            parameters.SetCommissionParams(values.GetProperty($"CommissionPer{unit}").GetDouble());
            if (unit == TradeUnit.Lot)
            {
                parameters.Currency = Required(values, "Currency").Trim().ToUpperInvariant();
                parameters.LotStep = values.GetProperty("LotStep").GetDouble();
                parameters.CommissionRate = values.GetProperty("CommissionRate").GetDouble();
            }
            return source;
        }
    }
}
