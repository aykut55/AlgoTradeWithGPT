using System.Collections;
using AlgoTrade.Core.Trading.Strategies;

namespace AlgoTrade.Core.Trading.Traders;

public enum OrderStatus : byte
{
    None = 0,
    OpenLong = 1,
    ShortToLong = 2,
    OpenShort = 3,
    LongToShort = 4,
    CloseLong = 5,
    CloseShort = 6,
    SkipLong = 7,
    SkipShort = 8,
    SkipFlat = 9
}

public sealed partial class TraderLists
{
    public int DataCount { get; private set; }
    public int LastBarIndex => BarCount == 0 ? -1 : FirstBarIndex + BarCount - 1;
    public int FirstBarIndex { get; private set; } = -1;
    public int BarCount { get; private set; }
    public double InitialCapital => _capital;

    // Strateji çağrılmadan önce kapanış fiyatıyla değerlenen pozisyon.
    public IReadOnlyList<sbyte> BeforeStrategyPositionsList { get; }
    public IReadOnlyList<double> BeforeStrategyGrossUnrealizedProfitPointsList { get; }
    public IReadOnlyList<double> BeforeStrategyGrossUnrealizedProfitContractPointsList { get; }
    public IReadOnlyList<double> BeforeStrategyGrossUnrealizedProfitAmountList { get; }
    public IReadOnlyList<double> BeforeStrategyGrossUnrealizedProfitPercentList { get; }
    public IReadOnlyList<double> BeforeStrategyGrossRealizedProfitAmountList { get; }
    public IReadOnlyList<double> BeforeStrategyTotalCommissionAmountList { get; }
    public IReadOnlyList<double> BeforeStrategyGrossBalanceAmountList { get; }
    public IReadOnlyList<double> BeforeStrategyNetBalanceAmountList { get; }
    public IReadOnlyList<double> BeforeStrategyGrossEquityAmountList { get; }
    public IReadOnlyList<double> BeforeStrategyNetEquityAmountList { get; }
    public IReadOnlyList<double> BeforeStrategyGrossBalancePercentList { get; }
    public IReadOnlyList<double> BeforeStrategyNetBalancePercentList { get; }
    public IReadOnlyList<double> BeforeStrategyGrossEquityPercentList { get; }
    public IReadOnlyList<double> BeforeStrategyNetEquityPercentList { get; }

    // Bar ve yön
    public IReadOnlyList<int> BarIndexList { get; }
    public IReadOnlyList<string> DirectionList { get; }
    public IReadOnlyList<double> ExecutionPriceList { get; }
    public IReadOnlyList<sbyte> PositionsList { get; }
    public IReadOnlyList<sbyte> SignalsList { get; }

    // İşlem izinleri ve emirler
    public IReadOnlyList<bool> IsTradeEnabledList { get; }
    public IReadOnlyList<bool> IsCloseEnabledList { get; }
    public IReadOnlyList<TradeSignals> OrderCommandList { get; }
    public IReadOnlyList<OrderStatus> OrderStatusList { get; }

    // Açık kâr/zarar ve çıkışlar
    public IReadOnlyList<double> GrossUnrealizedProfitContractPointsList { get; }

    public IReadOnlyList<double> GrossUnrealizedProfitPointsList { get; }
    public IReadOnlyList<double> GrossUnrealizedProfitAmountList { get; }
    public IReadOnlyList<double> GrossUnrealizedProfitPercentList { get; }
    public IReadOnlyList<bool> TakeProfitList { get; }
    public IReadOnlyList<bool> StopLossList { get; }
    public IReadOnlyList<double> TrailingStopList { get; }

    // Sayaçlar
    public IReadOnlyList<int> TradeCountList { get; }
    public IReadOnlyList<int> BuyCountList { get; }
    public IReadOnlyList<int> SellCountList { get; }
    public IReadOnlyList<int> FlatCountList { get; }
    public IReadOnlyList<int> SkipCountList { get; }
    public IReadOnlyList<int> ProfitableBarCountList { get; }
    public IReadOnlyList<int> LosingBarCountList { get; }

    // Miktar ve komisyon
    public IReadOnlyList<double> ContractCountList { get; }
    public IReadOnlyList<double> QuantityList { get; }
    public IReadOnlyList<double> MicroQuantityList { get; }
    public IReadOnlyList<double> LastQuantityList { get; }
    public IReadOnlyList<double> LastMicroQuantityList { get; }
    public IReadOnlyList<double> CommissionQuantityList { get; }
    public IReadOnlyList<double> CommissionMicroQuantityList { get; }
    public IReadOnlyList<int> CommissionTradeCountList { get; }
    public IReadOnlyList<double> CommissionAmountList { get; }
    public IReadOnlyList<double> TotalCommissionAmountList { get; }

    public IReadOnlyList<double> CommissionPercentList { get; }
    public IReadOnlyList<double> TotalCommissionPercentList { get; }

    // Kapanan işlemlerin birikimli sonucu
    public IReadOnlyList<double> GrossRealizedProfitPointsList { get; }
    public IReadOnlyList<double> GrossRealizedProfitContractPointsList { get; }
    public IReadOnlyList<double> GrossRealizedProfitAmountList { get; }
    public IReadOnlyList<double> GrossRealizedProfitPercentList { get; }
    public IReadOnlyList<double> NetRealizedProfitAmountList { get; }
    public IReadOnlyList<double> NetRealizedProfitPercentList { get; }

    // Bakiye ve açık pozisyon dahil toplam varlık
    public IReadOnlyList<double> GrossBalancePercentList { get; }
    public IReadOnlyList<double> NetBalancePercentList { get; }
    public IReadOnlyList<double> GrossEquityAmountList { get; }
    public IReadOnlyList<double> NetEquityAmountList { get; }
    public IReadOnlyList<double> GrossEquityPercentList => GrossReturnAmountPercentList;
    public IReadOnlyList<double> NetEquityPercentList => NetReturnAmountPercentList;

    // Brüt bakiye ve getiri
    public IReadOnlyList<double> GrossBalancePointsList { get; }
    public IReadOnlyList<double> GrossBalanceAmountList { get; }
    public IReadOnlyList<double> GrossReturnPointsList { get; }
    public IReadOnlyList<double> GrossReturnAmountList { get; }
    public IReadOnlyList<double> GrossReturnPointsPercentList { get; }
    public IReadOnlyList<double> GrossReturnAmountPercentList { get; }

    // Net bakiye ve getiri
    public IReadOnlyList<double> NetBalancePointsList { get; }
    public IReadOnlyList<double> NetBalanceAmountList { get; }
    public IReadOnlyList<double> NetReturnPointsList { get; }
    public IReadOnlyList<double> NetReturnAmountList { get; }
    public IReadOnlyList<double> NetReturnPointsPercentList { get; }
    public IReadOnlyList<double> NetReturnAmountPercentList { get; }

    public TraderLists()
    {
        // Henüz hesaplanmayan sütunlar tek bir salt okunur sıfır serisini paylaşır.
        var zeros = new Series<double>(this, i => 0);
        TrailingStopList = zeros;
        MicroQuantityList = zeros;
        LastMicroQuantityList = zeros;
        CommissionMicroQuantityList = zeros;
        GrossBalancePointsList = zeros;
        GrossReturnPointsPercentList = zeros;
        NetBalancePointsList = zeros;
        NetReturnPointsList = zeros;
        NetReturnPointsPercentList = zeros;

        BeforeStrategyPositionsList = new Series<sbyte>(this, i => (sbyte)BeforeState(i).Direction, Phase.Before);
        BeforeStrategyGrossUnrealizedProfitPointsList = new Series<double>(this, i => BarAt(i).BeforeProfitPoints, Phase.Before);
        BeforeStrategyGrossUnrealizedProfitContractPointsList = new Series<double>(this,
            i => Position.CalculateContractPoints(BarAt(i).BeforeProfitPoints, BeforeState(i).ContractCount), Phase.Before);
        BeforeStrategyGrossUnrealizedProfitAmountList = new Series<double>(this, i => Position.CalculateAmount(BarAt(i).BeforeProfitPoints, BeforeState(i).Quantity), Phase.Before);
        BeforeStrategyGrossUnrealizedProfitPercentList = new Series<double>(this, i => Position.CalculatePercent(BarAt(i).BeforeProfitPoints, BeforeState(i).Price), Phase.Before);
        BeforeStrategyGrossRealizedProfitAmountList = new Series<double>(this, i => BeforeState(i).RealizedAmount, Phase.Before);
        BeforeStrategyTotalCommissionAmountList = new Series<double>(this, i => BeforeState(i).TotalCommission, Phase.Before);
        BeforeStrategyGrossBalanceAmountList = new Series<double>(this, i => _capital + BeforeStrategyGrossRealizedProfitAmountList[i], Phase.Always);
        BeforeStrategyNetBalanceAmountList = new Series<double>(this, i => BeforeStrategyGrossBalanceAmountList[i] - BeforeStrategyTotalCommissionAmountList[i], Phase.Always);
        BeforeStrategyGrossEquityAmountList = new Series<double>(this, i => BeforeStrategyGrossBalanceAmountList[i] + BeforeStrategyGrossUnrealizedProfitAmountList[i], Phase.Always);
        BeforeStrategyNetEquityAmountList = new Series<double>(this, i => BeforeStrategyNetBalanceAmountList[i] + BeforeStrategyGrossUnrealizedProfitAmountList[i], Phase.Always);
        BeforeStrategyGrossBalancePercentList = new Series<double>(this, i => Percent(BeforeStrategyGrossRealizedProfitAmountList[i], _capital), Phase.Before);
        BeforeStrategyNetBalancePercentList = new Series<double>(this, i => Percent(BeforeStrategyNetBalanceAmountList[i] - _capital, _capital), Phase.Before);
        BeforeStrategyGrossEquityPercentList = new Series<double>(this, i => Percent(BeforeStrategyGrossEquityAmountList[i] - _capital, _capital), Phase.Before);
        BeforeStrategyNetEquityPercentList = new Series<double>(this, i => Percent(BeforeStrategyNetEquityAmountList[i] - _capital, _capital), Phase.Before);
        IsTradeEnabledList = new Series<bool>(this, i => BarAt(i).CanOpen, Phase.Before);
        IsCloseEnabledList = new Series<bool>(this, i => BeforeState(i).Direction != PositionType.Flat, Phase.Before);

        BarIndexList = new Series<int>(this, i => i, Phase.Always);
        DirectionList = new Series<string>(this, i => Changed(i) ? State(i).Direction.ToString() : string.Empty, initial: string.Empty);
        ExecutionPriceList = new Series<double>(this, i => Changed(i) ? State(i).Price : 0);
        PositionsList = new Series<sbyte>(this, i => (sbyte)State(i).Direction);
        SignalsList = new Series<sbyte>(this, i => BarAt(i).Signal);

        OrderCommandList = new Series<TradeSignals>(this, i => BarAt(i).Command);
        OrderStatusList = new Series<OrderStatus>(this, i => Status(i));

        GrossUnrealizedProfitPointsList = new Series<double>(this, i => BarAt(i).ProfitPoints);
        GrossUnrealizedProfitContractPointsList = new Series<double>(this,
            i => Position.CalculateContractPoints(BarAt(i).ProfitPoints, State(i).ContractCount));
        GrossUnrealizedProfitAmountList = new Series<double>(this, i => Position.CalculateAmount(BarAt(i).ProfitPoints, State(i).Quantity));
        GrossUnrealizedProfitPercentList = new Series<double>(this, i => Position.CalculatePercent(BarAt(i).ProfitPoints, State(i).Price));
        TakeProfitList = new Series<bool>(this, i => BarAt(i).Exit == TradeSignals.TakeProfit);
        StopLossList = new Series<bool>(this, i => BarAt(i).Exit == TradeSignals.StopLoss);

        TradeCountList = new Series<int>(this, i => BarAt(i).StateIndex);
        BuyCountList = new Series<int>(this, i => State(i).Buys);
        SellCountList = new Series<int>(this, i => State(i).Sells);
        FlatCountList = new Series<int>(this, i => State(i).Flats);
        SkipCountList = new Series<int>(this, i => BarAt(i).Skips);
        ProfitableBarCountList = new Series<int>(this, i => BarAt(i).Wins);
        LosingBarCountList = new Series<int>(this, i => BarAt(i).Losses);

        ContractCountList = new Series<double>(this, i => State(i).ContractCount);
        QuantityList = new Series<double>(this, i => State(i).Quantity);
        LastQuantityList = new Series<double>(this, i => Changed(i) ? State(i).Quantity : 0);
        CommissionQuantityList = new Series<double>(this, i => State(i).Volume);
        CommissionTradeCountList = new Series<int>(this, i => State(i).Legs);
        CommissionAmountList = new Series<double>(this, i => Changed(i) ? State(i).Commission : 0);
        TotalCommissionAmountList = new Series<double>(this, i => State(i).TotalCommission);

        CommissionPercentList = new Series<double>(this, i => Percent(CommissionAmountList[i], _capital));
        TotalCommissionPercentList = new Series<double>(this, i => Percent(TotalCommissionAmountList[i], _capital));

        GrossRealizedProfitPointsList = new Series<double>(this, i => State(i).RealizedPoints);
        GrossRealizedProfitContractPointsList = new Series<double>(this, i => State(i).RealizedContractPoints);
        GrossRealizedProfitAmountList = new Series<double>(this, i => State(i).RealizedAmount);
        GrossRealizedProfitPercentList = new Series<double>(this, i => Percent(GrossRealizedProfitAmountList[i], _capital));
        NetRealizedProfitAmountList = new Series<double>(this, i => State(i).RealizedAmount - State(i).ClosedCommission);
        NetRealizedProfitPercentList = new Series<double>(this, i => Percent(NetRealizedProfitAmountList[i], _capital));

        // Açık pozisyonun giriş komisyonu da gerçekleştiği anda bakiyeden düşer.
        GrossBalanceAmountList = new Series<double>(this, i => _capital + GrossRealizedProfitAmountList[i], Phase.Always);
        NetBalanceAmountList = new Series<double>(this, i => GrossBalanceAmountList[i] - TotalCommissionAmountList[i], Phase.Always);
        GrossBalancePercentList = GrossRealizedProfitPercentList;
        NetBalancePercentList = new Series<double>(this, i => Percent(GrossRealizedProfitAmountList[i] - TotalCommissionAmountList[i], _capital));

        GrossReturnPointsList = new Series<double>(this, i => GrossRealizedProfitPointsList[i] + GrossUnrealizedProfitPointsList[i]);
        GrossReturnAmountList = new Series<double>(this, i => GrossRealizedProfitAmountList[i] + GrossUnrealizedProfitAmountList[i]);
        NetReturnAmountList = new Series<double>(this, i => GrossReturnAmountList[i] - TotalCommissionAmountList[i]);
        GrossReturnAmountPercentList = new Series<double>(this, i => Percent(GrossReturnAmountList[i], _capital));
        NetReturnAmountPercentList = new Series<double>(this, i => Percent(NetReturnAmountList[i], _capital));
        GrossEquityAmountList = new Series<double>(this, i => _capital + GrossReturnAmountList[i], Phase.Always);
        NetEquityAmountList = new Series<double>(this, i => _capital + NetReturnAmountList[i], Phase.Always);

        GrossDrawdownAmountList = new Series<double>(this, i => _peaks[i - FirstBarIndex] - GrossEquityAmountList[i], Phase.Final);
        GrossDrawdownPercentList = new Series<double>(this, i => Percent(GrossDrawdownAmountList[i], _peaks[i - FirstBarIndex]), Phase.Final);
        NormalizedGrossEquityList = new Series<double>(this, i => Percent(GrossEquityAmountList[i], _capital), Phase.Final, initial: 100);
    }

    // Sütunlar aynı bar kayıtlarını kullanır. Okuma sırasında yeni dizi oluşturulmaz.
    private enum Phase { Always, Before, After, Final }

    private sealed class Series<T>(TraderLists owner, Func<int, T> read, Phase phase = Phase.After, T initial = default!) : IReadOnlyList<T>
    {
        public int Count => owner.DataCount;

        public T this[int index]
        {
            get
            {
                if ((uint)index >= (uint)Count)
                    throw new ArgumentOutOfRangeException(nameof(index));

                int offset = index - owner.FirstBarIndex;
                bool available = phase switch
                {
                    Phase.Always => true,
                    Phase.Before => (uint)offset < (uint)owner._bars.Count,
                    Phase.Final => owner.IsFinalized && (uint)offset < (uint)owner.BarCount,
                    _ => (uint)offset < (uint)owner.BarCount
                };

                return available ? read(index) : initial;
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < Count; i++)
                yield return this[i];
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
