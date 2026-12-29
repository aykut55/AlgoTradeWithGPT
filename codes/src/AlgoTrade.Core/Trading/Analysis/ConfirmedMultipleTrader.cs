using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Analysis;

// Çocukların oyları ve yeniden giriş kuralları önce MainTrader'a uygulanır.
// Teyit yalnızca bu hesabın gerçekleşen pozisyonunu izler.
public sealed class ConfirmedMultipleTrader : ConfirmedTrader
{
    public const string DirectoryName = "confirmedMultipleTrader";
    public override string OutputName => DirectoryName;
    public MultipleTrader Group { get; }

    public ConfirmedMultipleTrader(AlgoTrader engine, ConfirmedSettings settings)
        : this(engine, settings, CreateGroup(engine))
    {
    }

    private ConfirmedMultipleTrader(AlgoTrader engine, ConfirmedSettings settings, MultipleTrader group)
        : base(engine, settings, group)
    {
        Group = group;
    }

    private static MultipleTrader CreateGroup(AlgoTrader engine)
    {
        // Yaşam döngüsünü iki hesabı birlikte ilerleten ConfirmedTrader yönetir.
        var group = new MultipleTrader();
        group.Configure(engine);
        return group;
    }
}
