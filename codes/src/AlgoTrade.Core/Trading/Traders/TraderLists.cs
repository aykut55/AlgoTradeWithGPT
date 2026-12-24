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
    public string StrategyName { get; internal set; } = string.Empty;
    public IReadOnlyList<StrategyParameter> StrategyParameters { get; internal set; } = [];
    public IReadOnlyList<StrategyPlot> PlotSeries { get; internal set; } = [];
    public IReadOnlyDictionary<string, double[]> PlotIndicators { get; internal set; } = new Dictionary<string, double[]>();
    public int DataCount { get; private set; }
    public int LastBarIndex => BarCount == 0 ? -1 : FirstBarIndex + BarCount - 1;
    public int FirstBarIndex { get; private set; } = -1;
    public int BarCount { get; private set; }
    public double InitialCapital => _capital;

    // Strateji çağrılmadan önce kapanış fiyatıyla değerlenen pozisyon.
    public IReadOnlyList<sbyte> BeforeStrategyPositionsList { get; }                   // Strateji öncesi. Gerçek pozisyon yönü (+1 Long, 0 Flat, -1 Short).
    public IReadOnlyList<double> BeforeStrategyGrossUnrealizedProfitPointsList { get; } // Strateji öncesi. Açık pozisyonun brüt puanı.
    public IReadOnlyList<double> BeforeStrategyGrossUnrealizedProfitContractPointsList { get; } // Strateji öncesi. Açık brüt puan × birim sayısı, çarpan hariç.
    public IReadOnlyList<double> BeforeStrategyGrossUnrealizedProfitAmountList { get; } // Strateji öncesi. Açık pozisyonun brüt parasal sonucu.
    public IReadOnlyList<double> BeforeStrategyGrossUnrealizedProfitPercentList { get; } // Strateji öncesi. Açık pozisyonun brüt puanı / giriş fiyatı (%).
    public IReadOnlyList<double> BeforeStrategyNetUnrealizedProfitPointsList { get; }  // Strateji öncesi. Açık pozisyonun net puanı, giriş komisyonu düşülür.
    public IReadOnlyList<double> BeforeStrategyNetUnrealizedProfitAmountList { get; }  // Strateji öncesi. Açık pozisyonun net parasal sonucu.
    public IReadOnlyList<double> BeforeStrategyNetUnrealizedProfitPercentList { get; } // Strateji öncesi. Açık pozisyonun net puanı / giriş fiyatı (%).
    public IReadOnlyList<double> BeforeStrategyGrossRealizedProfitPointsList { get; }  // Strateji öncesi. Kapanan işlemlerin birikimli brüt puanı.
    public IReadOnlyList<double> BeforeStrategyGrossRealizedProfitAmountList { get; }  // Strateji öncesi. Kapanan işlemlerin birikimli brüt parasal sonucu.
    public IReadOnlyList<double> BeforeStrategyGrossRealizedProfitPercentList { get; } // Strateji öncesi. Kapanan işlemlerin brüt tutarı / başlangıç sermayesi (%).
    public IReadOnlyList<double> BeforeStrategyNetRealizedProfitPointsList { get; }    // Strateji öncesi. Kapanan işlemlerin birikimli net puanı.
    public IReadOnlyList<double> BeforeStrategyNetRealizedProfitAmountList { get; }    // Strateji öncesi. Kapanan işlemlerin birikimli net parasal sonucu.
    public IReadOnlyList<double> BeforeStrategyNetRealizedProfitPercentList { get; }   // Strateji öncesi. Kapanan işlemlerin net tutarı / başlangıç sermayesi (%).
    public IReadOnlyList<double> BeforeStrategyTotalCommissionPointsList { get; }      // Strateji öncesi. Tüm giriş ve çıkış komisyonlarının birikimli puan karşılığı.
    public IReadOnlyList<double> BeforeStrategyTotalCommissionPercentList { get; }     // Strateji öncesi. Toplam komisyon / başlangıç sermayesi (%).
    public IReadOnlyList<double> BeforeStrategyGrossReturnPointsList { get; }          // Strateji öncesi. Açık ve kapanmış işlemlerin toplam brüt puanı.
    public IReadOnlyList<double> BeforeStrategyGrossReturnAmountList { get; }          // Strateji öncesi. Açık pozisyon dahil brüt getiri, başlangıç sermayesi hariç (ilk değer 0).
    public IReadOnlyList<double> BeforeStrategyGrossReturnAmountPercentList { get; }   // Strateji öncesi. Toplam brüt getiri / başlangıç sermayesi (%).
    public IReadOnlyList<double> BeforeStrategyNetReturnPointsList { get; }            // Strateji öncesi. Açık ve kapanmış işlemlerin toplam net puanı.
    public IReadOnlyList<double> BeforeStrategyNetReturnAmountList { get; }            // Strateji öncesi. Komisyon sonrası getiri, başlangıç sermayesi hariç (ilk değer 0).
    public IReadOnlyList<double> BeforeStrategyNetReturnAmountPercentList { get; }     // Strateji öncesi. Toplam net getiri / başlangıç sermayesi (%).
    public IReadOnlyList<double> BeforeStrategyTotalCommissionAmountList { get; }      // Strateji öncesi. Başlangıçtan bu bara kadar ödenen toplam komisyon.
    public IReadOnlyList<double> BeforeStrategyGrossBalanceAmountList { get; }         // Strateji öncesi. Başlangıç sermayesi + gerçekleşmiş brüt sonuç.
    public IReadOnlyList<double> BeforeStrategyNetBalanceAmountList { get; }           // Strateji öncesi. Brüt bakiye eksi açık pozisyonun girişi dahil tüm komisyonlar.
    public IReadOnlyList<double> BeforeStrategyGrossEquityAmountList { get; }          // Strateji öncesi. Başlangıç sermayesi + toplam brüt getiri.
    public IReadOnlyList<double> BeforeStrategyNetEquityAmountList { get; }            // Strateji öncesi. Başlangıç sermayesi + toplam net getiri.
    public IReadOnlyList<double> BeforeStrategyGrossBalancePercentList { get; }        // Strateji öncesi. Başlangıç sermayesine göre brüt bakiye değişimi (%).
    public IReadOnlyList<double> BeforeStrategyNetBalancePercentList { get; }          // Strateji öncesi. Başlangıç sermayesine göre net bakiye değişimi (%).
    public IReadOnlyList<double> BeforeStrategyGrossEquityPercentList { get; }         // Strateji öncesi. Başlangıç sermayesine göre brüt özsermaye değişimi (%).
    public IReadOnlyList<double> BeforeStrategyNetEquityPercentList { get; }           // Strateji öncesi. Başlangıç sermayesine göre net özsermaye değişimi (%).

    // Bar ve yön
    public IReadOnlyList<int> BarIndexList { get; }                                    // Yüklenen serideki sıfır tabanlı bar indeksi.
    public IReadOnlyList<string> DirectionList { get; }                                // Yön değiştiğinde yeni yönün adı, diğer barlarda boş.
    public IReadOnlyList<double> ExecutionPriceList { get; }                           // Bu bardaki işlem fiyatı, işlem yoksa 0.
    public IReadOnlyList<sbyte> PositionsList { get; }                                 // Gerçek pozisyon yönü (+1 Long, 0 Flat, -1 Short).
    public IReadOnlyList<sbyte> SignalsList { get; }                                   // Son strateji yönü (+1 Al, 0 Flat, -1 Sat).

    // İşlem izinleri ve emirler
    public IReadOnlyList<bool> IsTradeEnabledList { get; }                             // Long veya Short açılmasına izin veriliyor mu?
    public IReadOnlyList<bool> IsCloseEnabledList { get; }                             // Strateji öncesinde kapatılabilecek açık pozisyon var mı?
    public IReadOnlyList<TradeSignals> OrderCommandList { get; }                       // Stratejinin bu barda ürettiği komut.
    public IReadOnlyList<TradeSignals> EffectiveCommandList { get; }
    public IReadOnlyList<TradeSignals> AppliedCommandList { get; }
    public IReadOnlyList<EntryBlockReason> EntryBlockReasonList { get; }
    public IReadOnlyList<bool> SessionEndedList { get; }
    public IReadOnlyList<double?> StopLossLevelList { get; }
    public IReadOnlyList<double?> TakeProfitLevelList { get; }
    public IReadOnlyList<double?> TrailingStopLevelList { get; }
    public IReadOnlyList<double?> SteppedExitLevelList { get; }
    public IReadOnlyList<OrderStatus> OrderStatusList { get; }                         // Bu bardaki pozisyon geçişi veya pas geçme durumu.

    // Açık kâr/zarar ve çıkışlar
    public IReadOnlyList<double> GrossUnrealizedProfitContractPointsList { get; }      // Açık brüt puan × birim sayısı, çarpan hariç.

    public IReadOnlyList<double> GrossUnrealizedProfitPointsList { get; }              // Açık pozisyonun brüt puanı.
    public IReadOnlyList<double> GrossUnrealizedProfitAmountList { get; }              // Açık pozisyonun brüt parasal sonucu.
    public IReadOnlyList<double> GrossUnrealizedProfitPercentList { get; }             // Açık pozisyonun brüt puanı / giriş fiyatı (%).
    public IReadOnlyList<double> NetUnrealizedProfitPointsList { get; }                // Açık pozisyonun net puanı, giriş komisyonu düşülür.
    public IReadOnlyList<double> NetUnrealizedProfitAmountList { get; }                // Açık pozisyonun net parasal sonucu.
    public IReadOnlyList<double> NetUnrealizedProfitPercentList { get; }               // Açık pozisyonun net puanı / giriş fiyatı (%).
    public IReadOnlyList<bool> TakeProfitList { get; }                                 // Bu barda kâr al sinyaliyle kapanış oldu mu?
    public IReadOnlyList<bool> StopLossList { get; }                                   // Bu barda zarar kes sinyaliyle kapanış oldu mu?
    public IReadOnlyList<double> TrailingStopList { get; }                             // TrailingStopLevelList seviyesi, pasifse 0.

    // Sayaçlar
    public IReadOnlyList<int> TradeCountList { get; }                                  // Toplam pozisyon değişimi, ters işlem bir kez sayılır.
    public IReadOnlyList<int> BuyCountList { get; }                                    // Toplam Long açılışı.
    public IReadOnlyList<int> SellCountList { get; }                                   // Toplam Short açılışı.
    public IReadOnlyList<int> FlatCountList { get; }                                   // Toplam Flat durumuna geçiş.
    public IReadOnlyList<int> SkipCountList { get; }                                   // Toplam pas geçme komutu.
    public IReadOnlyList<int> ProfitableBarCountList { get; }                          // Açık brüt kârla kapanan bar sayısı.
    public IReadOnlyList<int> LosingBarCountList { get; }                              // Açık brüt zararla kapanan bar sayısı.

    // Miktar ve komisyon
    public IReadOnlyList<double> UnitCountList { get; }
    public IReadOnlyList<double> ShareCountList { get; }
    public IReadOnlyList<double> LotCountList { get; }
    public IReadOnlyList<double> ContractCountList { get; }                            // Açık pozisyondaki kontrat sayısı.
    public IReadOnlyList<double> QuantityList { get; }                                 // Birim sayısı × çarpan.
    public IReadOnlyList<double> MicroQuantityList { get; }                            // Mikro miktar, henüz hesaplanmıyor.
    public IReadOnlyList<double> LastQuantityList { get; }                             // İşlem barında pozisyonun yeni miktarı, diğer barlarda 0.
    public IReadOnlyList<double> LastMicroQuantityList { get; }                        // İşlem sonrası mikro miktar, henüz hesaplanmıyor.
    public IReadOnlyList<double> CommissionQuantityList { get; }                       // Komisyon alınan toplam birim sayısı, iki yön dahil.
    public IReadOnlyList<double> CommissionMicroQuantityList { get; }                  // Komisyona tabi mikro miktar, henüz hesaplanmıyor.
    public IReadOnlyList<int> CommissionTradeCountList { get; }                        // Ücretlendirilen işlem bacağı sayısı, ters işlem iki kez sayılır.
    public IReadOnlyList<double> CommissionPointsList { get; }                         // Bu barda ödenen komisyonun puan karşılığı.
    public IReadOnlyList<double> TotalCommissionPointsList { get; }                    // Tüm giriş ve çıkış komisyonlarının birikimli puan karşılığı.
    public IReadOnlyList<double> CommissionAmountList { get; }                         // Bu bardaki komisyon tutarı, ters işlemde iki ücret.
    public IReadOnlyList<double> TotalCommissionAmountList { get; }                    // Başlangıçtan bu bara kadar ödenen toplam komisyon.

    public IReadOnlyList<double> CommissionPercentList { get; }                        // Bu barın komisyonu / başlangıç sermayesi (%).
    public IReadOnlyList<double> TotalCommissionPercentList { get; }                   // Toplam komisyon / başlangıç sermayesi (%).

    // Kapanan işlemlerin birikimli sonucu
    public IReadOnlyList<double> GrossRealizedProfitPointsList { get; }                // Kapanan işlemlerin birikimli brüt puanı.
    public IReadOnlyList<double> GrossRealizedProfitContractPointsList { get; }        // Kapanan işlemlerin birim sayısıyla ağırlıklandırılmış brüt puan toplamı.
    public IReadOnlyList<double> GrossRealizedProfitAmountList { get; }                // Kapanan işlemlerin birikimli brüt parasal sonucu.
    public IReadOnlyList<double> GrossRealizedProfitPercentList { get; }               // Kapanan işlemlerin brüt tutarı / başlangıç sermayesi (%).
    public IReadOnlyList<double> NetRealizedProfitPointsList { get; }                  // Kapanan işlemlerin birikimli net puanı.
    public IReadOnlyList<double> NetRealizedProfitAmountList { get; }                  // Kapanan işlemlerin birikimli net parasal sonucu.
    public IReadOnlyList<double> NetRealizedProfitPercentList { get; }                 // Kapanan işlemlerin net tutarı / başlangıç sermayesi (%).

    // Bakiye ve açık pozisyon dahil toplam varlık
    public IReadOnlyList<double> GrossBalancePercentList { get; }                      // Başlangıç sermayesine göre brüt bakiye değişimi (%).
    public IReadOnlyList<double> NetBalancePercentList { get; }                        // Başlangıç sermayesine göre net bakiye değişimi (%).
    public IReadOnlyList<double> GrossEquityAmountList { get; }                        // Başlangıç sermayesi + toplam brüt getiri.
    public IReadOnlyList<double> NetEquityAmountList { get; }                          // Başlangıç sermayesi + toplam net getiri.
    public IReadOnlyList<double> GrossEquityPercentList => GrossReturnAmountPercentList; // Başlangıç sermayesine göre brüt özsermaye değişimi (%).
    public IReadOnlyList<double> NetEquityPercentList => NetReturnAmountPercentList;   // Başlangıç sermayesine göre net özsermaye değişimi (%).

    // Brüt bakiye ve getiri
    public IReadOnlyList<double> GrossBalancePointsList { get; }                       // Başlangıç değeri + brüt puan getirisi.
    public IReadOnlyList<double> GrossBalanceAmountList { get; }                       // Başlangıç sermayesi + gerçekleşmiş brüt sonuç.
    public IReadOnlyList<double> GrossReturnPointsList { get; }                        // Açık ve kapanmış işlemlerin toplam brüt puanı.
    public IReadOnlyList<double> GrossReturnAmountList { get; }                        // Açık pozisyon dahil brüt getiri, başlangıç sermayesi hariç (ilk değer 0).
    public IReadOnlyList<double> GrossReturnPointsPercentList { get; }                 // Brüt puan getirisinin başlangıç değerine oranı (%).
    public IReadOnlyList<double> GrossReturnAmountPercentList { get; }                 // Toplam brüt getiri / başlangıç sermayesi (%).

    // Net bakiye ve getiri
    public IReadOnlyList<double> NetBalancePointsList { get; }                         // Başlangıç değeri + net puan getirisi.
    public IReadOnlyList<double> NetBalanceAmountList { get; }                         // Brüt bakiye eksi açık pozisyonun girişi dahil tüm komisyonlar.
    public IReadOnlyList<double> NetReturnPointsList { get; }                          // Açık ve kapanmış işlemlerin toplam net puanı.
    public IReadOnlyList<double> NetReturnAmountList { get; }                          // Komisyon sonrası getiri, başlangıç sermayesi hariç (ilk değer 0).
    public IReadOnlyList<double> NetReturnPointsPercentList { get; }                   // Net puan getirisinin başlangıç değerine oranı (%).
    public IReadOnlyList<double> NetReturnAmountPercentList { get; }                   // Toplam net getiri / başlangıç sermayesi (%).

    public TraderLists()
    {
        // Henüz hesaplanmayan sütunlar tek bir salt okunur sıfır serisini paylaşır.
        var zeros = new Series<double>(this, i => 0);
        MicroQuantityList = zeros;
        LastMicroQuantityList = zeros;
        CommissionMicroQuantityList = zeros;

        BeforeStrategyPositionsList = new Series<sbyte>(this, i => (sbyte)BeforeState(i).Direction, Phase.Before);
        BeforeStrategyGrossUnrealizedProfitPointsList = new Series<double>(this, i => BarAt(i).BeforeProfitPoints, Phase.Before);
        BeforeStrategyGrossUnrealizedProfitContractPointsList = new Series<double>(this,
            i => Position.CalculateContractPoints(BarAt(i).BeforeProfitPoints, BeforeState(i).UnitCount), Phase.Before);
        BeforeStrategyGrossUnrealizedProfitAmountList = new Series<double>(this, i => Position.CalculateAmount(BarAt(i).BeforeProfitPoints, BeforeState(i).Quantity), Phase.Before);
        BeforeStrategyGrossUnrealizedProfitPercentList = new Series<double>(this, i => Position.CalculatePercent(BarAt(i).BeforeProfitPoints, BeforeState(i).Price), Phase.Before);
        BeforeStrategyNetUnrealizedProfitPointsList = new Series<double>(this, i => BarAt(i).BeforeProfitPoints - BeforeState(i).EntryCommissionPoints, Phase.Before);
        BeforeStrategyNetUnrealizedProfitAmountList = new Series<double>(this, i => BeforeStrategyGrossUnrealizedProfitAmountList[i] - BeforeState(i).EntryCommission, Phase.Before);
        BeforeStrategyNetUnrealizedProfitPercentList = new Series<double>(this, i => Position.CalculatePercent(BeforeStrategyNetUnrealizedProfitPointsList[i], BeforeState(i).Price), Phase.Before);
        BeforeStrategyGrossRealizedProfitPointsList = new Series<double>(this, i => BeforeState(i).RealizedPoints, Phase.Before);
        BeforeStrategyGrossRealizedProfitAmountList = new Series<double>(this, i => BeforeState(i).RealizedAmount, Phase.Before);
        BeforeStrategyGrossRealizedProfitPercentList = new Series<double>(this, i => Percent(BeforeState(i).RealizedAmount, _capital), Phase.Before);
        BeforeStrategyNetRealizedProfitPointsList = new Series<double>(this, i => BeforeState(i).RealizedPoints - BeforeState(i).ClosedCommissionPoints, Phase.Before);
        BeforeStrategyNetRealizedProfitAmountList = new Series<double>(this, i => BeforeState(i).RealizedAmount - BeforeState(i).ClosedCommission, Phase.Before);
        BeforeStrategyNetRealizedProfitPercentList = new Series<double>(this, i => Percent(BeforeStrategyNetRealizedProfitAmountList[i], _capital), Phase.Before);
        BeforeStrategyTotalCommissionPointsList = new Series<double>(this, i => BeforeState(i).TotalCommissionPoints, Phase.Before);
        BeforeStrategyTotalCommissionPercentList = new Series<double>(this, i => Percent(BeforeState(i).TotalCommission, _capital), Phase.Before);
        BeforeStrategyGrossReturnPointsList = new Series<double>(this, i => BeforeStrategyGrossRealizedProfitPointsList[i] + BeforeStrategyGrossUnrealizedProfitPointsList[i], Phase.Before);
        BeforeStrategyGrossReturnAmountList = new Series<double>(this, i => BeforeStrategyGrossRealizedProfitAmountList[i] + BeforeStrategyGrossUnrealizedProfitAmountList[i], Phase.Before);
        BeforeStrategyGrossReturnAmountPercentList = new Series<double>(this, i => Percent(BeforeStrategyGrossReturnAmountList[i], _capital), Phase.Before);
        BeforeStrategyNetReturnPointsList = new Series<double>(this, i => BeforeStrategyNetRealizedProfitPointsList[i] + BeforeStrategyNetUnrealizedProfitPointsList[i], Phase.Before);
        BeforeStrategyNetReturnAmountList = new Series<double>(this, i => BeforeStrategyNetRealizedProfitAmountList[i] + BeforeStrategyNetUnrealizedProfitAmountList[i], Phase.Before);
        BeforeStrategyNetReturnAmountPercentList = new Series<double>(this, i => Percent(BeforeStrategyNetReturnAmountList[i], _capital), Phase.Before);
        BeforeStrategyTotalCommissionAmountList = new Series<double>(this, i => BeforeState(i).TotalCommission, Phase.Before);
        BeforeStrategyGrossBalanceAmountList = new Series<double>(this, i => _capital + BeforeStrategyGrossRealizedProfitAmountList[i], Phase.Always);
        BeforeStrategyNetBalanceAmountList = new Series<double>(this, i => BeforeStrategyGrossBalanceAmountList[i] - BeforeStrategyTotalCommissionAmountList[i], Phase.Always);
        BeforeStrategyGrossEquityAmountList = new Series<double>(this, i => BeforeStrategyGrossBalanceAmountList[i] + BeforeStrategyGrossUnrealizedProfitAmountList[i], Phase.Always);
        BeforeStrategyNetEquityAmountList = new Series<double>(this, i => BeforeStrategyNetBalanceAmountList[i] + BeforeStrategyGrossUnrealizedProfitAmountList[i], Phase.Always);
        BeforeStrategyGrossBalancePercentList = new Series<double>(this, i => Percent(BeforeStrategyGrossRealizedProfitAmountList[i], _capital), Phase.Before);
        BeforeStrategyNetBalancePercentList = new Series<double>(this, i => Percent(BeforeStrategyNetBalanceAmountList[i] - _capital, _capital), Phase.Before);
        BeforeStrategyGrossEquityPercentList = BeforeStrategyGrossReturnAmountPercentList;
        BeforeStrategyNetEquityPercentList = BeforeStrategyNetReturnAmountPercentList;
        IsTradeEnabledList = new Series<bool>(this, i => BarAt(i).CanOpen, Phase.Before);
        IsCloseEnabledList = new Series<bool>(this, i => BeforeState(i).Direction != PositionType.Flat, Phase.Before);

        BarIndexList = new Series<int>(this, i => i, Phase.Always);
        DirectionList = new Series<string>(this, i => Changed(i) ? State(i).Direction.ToString() : string.Empty, initial: string.Empty);
        ExecutionPriceList = new Series<double>(this, i => Changed(i) ? State(i).Price : 0);
        PositionsList = new Series<sbyte>(this, i => (sbyte)State(i).Direction);
        SignalsList = new Series<sbyte>(this, i => BarAt(i).Signal);

        OrderCommandList = new Series<TradeSignals>(this, i => (TradeSignals)BarAt(i).StrategyCommand);
        EffectiveCommandList = new Series<TradeSignals>(this, i => BarAt(i).Command);
        AppliedCommandList = new Series<TradeSignals>(this, i => (TradeSignals)BarAt(i).AppliedCommand);
        EntryBlockReasonList = new Series<EntryBlockReason>(this, i => BarAt(i).EntryBlock);
        SessionEndedList = new Series<bool>(this, i => BarAt(i).SessionEnded, Phase.Before);
        StopLossLevelList = new Series<double?>(this, i => BeforeState(i).StopLossLevel, Phase.Before);
        TakeProfitLevelList = new Series<double?>(this, i => BeforeState(i).TakeProfitLevel, Phase.Before);
        TrailingStopLevelList = new Series<double?>(this, i => _dynamicLevels.Count == 0 ? null : _dynamicLevels[i - FirstBarIndex].Trail, Phase.Before);
        TrailingStopList = new Series<double>(this, i => TrailingStopLevelList[i] ?? 0, Phase.Before);
        SteppedExitLevelList = new Series<double?>(this, i => _dynamicLevels.Count == 0 ? null : _dynamicLevels[i - FirstBarIndex].Step, Phase.Before);
        OrderStatusList = new Series<OrderStatus>(this, i => Status(i));

        GrossUnrealizedProfitPointsList = new Series<double>(this, i => BarAt(i).ProfitPoints);
        GrossUnrealizedProfitContractPointsList = new Series<double>(this,
            i => Position.CalculateContractPoints(BarAt(i).ProfitPoints, State(i).UnitCount));
        GrossUnrealizedProfitAmountList = new Series<double>(this, i => Position.CalculateAmount(BarAt(i).ProfitPoints, State(i).Quantity));
        GrossUnrealizedProfitPercentList = new Series<double>(this, i => Position.CalculatePercent(BarAt(i).ProfitPoints, State(i).Price));
        NetUnrealizedProfitPointsList = new Series<double>(this, i => BarAt(i).ProfitPoints - State(i).EntryCommissionPoints);
        NetUnrealizedProfitAmountList = new Series<double>(this, i => GrossUnrealizedProfitAmountList[i] - State(i).EntryCommission);
        NetUnrealizedProfitPercentList = new Series<double>(this, i => Position.CalculatePercent(NetUnrealizedProfitPointsList[i], State(i).Price));
        TakeProfitList = new Series<bool>(this, i => BarAt(i).Exit == TradeSignals.TakeProfit);
        StopLossList = new Series<bool>(this, i => BarAt(i).Exit == TradeSignals.StopLoss);

        TradeCountList = new Series<int>(this, i => BarAt(i).StateIndex);
        BuyCountList = new Series<int>(this, i => State(i).Buys);
        SellCountList = new Series<int>(this, i => State(i).Sells);
        FlatCountList = new Series<int>(this, i => State(i).Flats);
        SkipCountList = new Series<int>(this, i => BarAt(i).Skips);
        ProfitableBarCountList = new Series<int>(this, i => BarAt(i).Wins);
        LosingBarCountList = new Series<int>(this, i => BarAt(i).Losses);

        UnitCountList = new Series<double>(this, i => State(i).UnitCount);
        ContractCountList = new Series<double>(this, i => State(i).Unit == TradeUnit.Contract ? State(i).UnitCount : 0);
        ShareCountList = new Series<double>(this, i => State(i).Unit == TradeUnit.Share ? State(i).UnitCount : 0);
        LotCountList = new Series<double>(this, i => State(i).Unit == TradeUnit.Lot ? State(i).UnitCount : 0);
        QuantityList = new Series<double>(this, i => State(i).Quantity);
        LastQuantityList = new Series<double>(this, i => Changed(i) ? State(i).Quantity : 0);
        CommissionQuantityList = new Series<double>(this, i => State(i).Volume);
        CommissionTradeCountList = new Series<int>(this, i => State(i).Legs);
        CommissionPointsList = new Series<double>(this, i => Changed(i) ? State(i).CommissionPoints : 0);
        TotalCommissionPointsList = new Series<double>(this, i => State(i).TotalCommissionPoints);
        CommissionAmountList = new Series<double>(this, i => Changed(i) ? State(i).Commission : 0);
        TotalCommissionAmountList = new Series<double>(this, i => State(i).TotalCommission);

        CommissionPercentList = new Series<double>(this, i => Percent(CommissionAmountList[i], _capital));
        TotalCommissionPercentList = new Series<double>(this, i => Percent(TotalCommissionAmountList[i], _capital));

        GrossRealizedProfitPointsList = new Series<double>(this, i => State(i).RealizedPoints);
        GrossRealizedProfitContractPointsList = new Series<double>(this, i => State(i).RealizedContractPoints);
        GrossRealizedProfitAmountList = new Series<double>(this, i => State(i).RealizedAmount);
        GrossRealizedProfitPercentList = new Series<double>(this, i => Percent(GrossRealizedProfitAmountList[i], _capital));
        NetRealizedProfitPointsList = new Series<double>(this, i => State(i).RealizedPoints - State(i).ClosedCommissionPoints);
        NetRealizedProfitAmountList = new Series<double>(this, i => State(i).RealizedAmount - State(i).ClosedCommission);
        NetRealizedProfitPercentList = new Series<double>(this, i => Percent(NetRealizedProfitAmountList[i], _capital));

        // Açık pozisyonun giriş komisyonu da gerçekleştiği anda bakiyeden düşer.
        GrossBalanceAmountList = new Series<double>(this, i => _capital + GrossRealizedProfitAmountList[i], Phase.Always);
        NetBalanceAmountList = new Series<double>(this, i => GrossBalanceAmountList[i] - TotalCommissionAmountList[i], Phase.Always);
        GrossBalancePercentList = GrossRealizedProfitPercentList;
        NetBalancePercentList = new Series<double>(this, i => Percent(GrossRealizedProfitAmountList[i] - TotalCommissionAmountList[i], _capital));

        GrossReturnPointsList = new Series<double>(this, i => GrossRealizedProfitPointsList[i] + GrossUnrealizedProfitPointsList[i]);
        GrossBalancePointsList = new Series<double>(this, i => _capital + GrossReturnPointsList[i], Phase.Always);
        GrossReturnPointsPercentList = new Series<double>(this, i => Percent(GrossReturnPointsList[i], _capital));
        GrossReturnAmountList = new Series<double>(this, i => GrossRealizedProfitAmountList[i] + GrossUnrealizedProfitAmountList[i]);
        NetReturnPointsList = new Series<double>(this, i => GrossReturnPointsList[i] - TotalCommissionPointsList[i]);
        NetBalancePointsList = new Series<double>(this, i => _capital + NetReturnPointsList[i], Phase.Always);
        NetReturnPointsPercentList = new Series<double>(this, i => Percent(NetReturnPointsList[i], _capital));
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
