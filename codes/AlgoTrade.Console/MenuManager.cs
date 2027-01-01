using System.Diagnostics;
using System.Text;

internal sealed class MenuManager
{
    private const string DefaultSelection = "5";
    private int timeoutSeconds;

    //Aykut Boorkmark 020 - İlk açılıştaki bekleme süresini sakla.
    public MenuManager(int timeoutSeconds)
    {
        this.timeoutSeconds = timeoutSeconds;
    }

    //Aykut Boorkmark 025 - Menü ekranını hazırla.
    public string ShowMainMenu()
    {
        PrintMenu();
        //Aykut Boorkmark 026 - Kullanıcının seçimini veya sürenin dolmasını bekle.
        string selection = ReadSelection(timeoutSeconds);
        timeoutSeconds = 0; // Geri sayım yalnızca ilk açılışta çalışır.
        //Aykut Boorkmark 028 - Seçimi Program.RunMenu metoduna döndür.
        return selection.Length == 0 ? DefaultSelection : selection.ToLowerInvariant();
    }

    private static void PrintMenu()
    {
        ConsoleOutput.WriteLine();
        ConsoleOutput.WriteLine("╔════════════════════════════════════════════════════════════════════╗");
        Row("    AlgoTrade — Main Menu");
        Divider();
        Row("[1]  Read Data");
        Divider("Trader");
        Row("[2]  SingleTrader");
        Row("[3]  MultipleTrader");
        Row("[4]  SingleTraderOptimizer                (Auto)");
        Row("[4a] SingleTraderOptimizer                (New)");
        Row("[4b] SingleTraderOptimizer                (Continue)");
        Divider("Read Data + Run");
        Row("[5]  Read Data + SingleTrader");
        Row("[6]  Read Data + MultipleTrader");
        Row("[7]  Read Data + SingleTraderOptimizer    (Auto)");
        Row("[7a] Read Data + SingleTraderOptimizer    (New)");
        Row("[7b] Read Data + SingleTraderOptimizer    (Continue)");
        Divider("Script");
        Row("[8]  Script Manager");
        Divider("Analysis");
        Row("[9]  ZigZag Analysis");
        Divider("DataPlotter");
        Row("[9a]  LightweightCharts");
        Row("[9b]  DearImGuiBundleDataPlotter");
        Row("[9c]  DearPyGuiDataPlotter");
        Divider("Trader Archives");
        Row("[9d]  SingleTrader - Plot Last SingleTrader Run");
        Row("[9e]  SingleTrader - Plot SingleTrader Archive");
        Row("[9f]  SingleTrader - Write SingleTrader Archive Reports");
        Row();
        Row("[9k]  MultipleTrader - Plot Last MultipleTrader Run");
        Row("[9j]  MultipleTrader - Plot MultipleTrader Archive");
        Row("[9l]  MultipleTrader - Write MultipleTrader Archive Reports");
        Row();
        Row("[9m]  Offline Replay Playlist");
        Divider("Shared");
        Row("[9g]  Report Viewer");
        Row("[9n]  Strategy Comparison Viewer");
        Divider("Optimization");
        Row("[9h]  Optimization Viewer");
        Divider("ZigZag");
        Row("[9i]  Plot ZigZag Archive");
        Divider("Entry Confirmation");
        Row("[10]  Read Data + Confirmed SingleTrader");
        Row("[10a] Plot Last Confirmed SingleTrader Run");
        Row("[10b] Plot Confirmed SingleTrader Archive");
        Row("[10c] Write Confirmed SingleTrader Archive Reports");
        Row();
        Row("[10d] Confirmed Optimization - Auto");
        Row("[10e] Confirmed Optimization - New");
        Row("[10f] Confirmed Optimization - Continue");
        Row("[10g] Confirmed Optimization Viewer");
        Row();
        Row("[13]  Read Data + Confirmed MultipleTrader");
        Row("[13a] Plot Last Confirmed MultipleTrader Run");
        Row("[13b] Plot Confirmed MultipleTrader Archive");
        Row("[13c] Write Confirmed MultipleTrader Archive Reports");
        Row();
        Row("[13d] Confirmed MultipleTrader Optimization - Auto");
        Row("[13e] Confirmed MultipleTrader Optimization - New");
        Row("[13f] Confirmed MultipleTrader Optimization - Continue");
        Row("[13g] Confirmed MultipleTrader Optimization Viewer");
        Row();
        Divider("Strategy Scanner");
        Row("[14]  Strategy Scanner - Auto");
        Row("[14a] Strategy Scanner - New");
        Row("[14b] Strategy Scanner - Continue");
        Row("[14c] Strategy Scanner Viewer");
        Row();
        Divider("Query");
        Row("[15]  Single Query");
        Row("[15a] Read Data + Single Query");
        Row("[15b] Plot Last Single Query");
        Row("[15c] Plot Single Query Archive");
        Row("[15d] Write Single Query Archive Reports");
        Row();
        Row("[16]  Multiple Query");
        Row("[16a] Read Data + Multiple Query");
        Row("[16b] Plot Last Multiple Query");
        Row("[16c] Plot Multiple Query Archive");
        Row("[16d] Write Multiple Query Archive Reports");
        Row();
        Row("[16g] Query Report Viewer");
        Row();
        Divider("Query Scanner");
        Row("[17]  Query Scanner - Auto");
        Row("[17a] Query Scanner - New");
        Row("[17b] Query Scanner - Continue");
        Row("[17c] Query Scanner Viewer");
        Row();
        Divider("PortfolioTrader");
        Row("[18]  Read Data + PortfolioTrader");
        Row("[18a] Portfolio Viewer - Last Run");
        Row("[18b] Portfolio Viewer - Archive");
        Row();
        Divider("Walk-Forward Optimization");
        Row("[19]  Read Data + Walk-Forward Optimization");
        Row("[19a] Walk-Forward Viewer - Last Run / Archive");
        Row("[19b] Walk-Forward - Confirmed SingleTrader");
        Row("[19c] Walk-Forward - Confirmed MultipleTrader");
        Row();
        Divider("External Indicators");
        Row("[20]  Run All External Indicator Tests");
        Row("[20a] QuanTAlib");
        Row("[20b] OoplesFinance");
        Row("[20c] Stock Indicators");
        Row("[20d] TaLibStandard");
        Row();
        // 11 ve 12 numarayla erişilebilir. Ana menüde yalnızca teyitli koşum grubunu göster.
        // PrintArchiveAnalyses();
        Divider();
        Row("[0]  Exit (Q / Esc)");
        Row();
        ConsoleOutput.WriteLine("╚════════════════════════════════════════════════════════════════════╝");
        ConsoleOutput.WriteLine();
    }

    private static void PrintArchiveAnalyses()
    {
        Divider("Position Analysis");
        Row("[11]  Position Analysis");
        Row("[11a] Plot Last Position Analysis");
        Row("[11b] Plot Position Analysis Archive");
        Divider("Entry Confirmation Analysis");
        Row("[12]  Entry Confirmation Analysis");
        Row("[12a] Plot Last Entry Confirmation");
        Row("[12b] Plot Entry Confirmation Archive");
    }

    internal static void ShowScriptManager()
    {
        ConsoleOutput.WriteLine("╔" + "═══ Script Manager ".PadRight(68, '═') + "╗");
        Row();
        Row("[1] Run Scripts");
        Row("[2] External Indicators");
        Row("[3] Custom File or Directory");
        Row();
        Row("[0] Back (Esc)");
        ConsoleOutput.WriteLine("╚" + new string('═', 68) + "╝");
        Console.Write("Selection: ");
    }

    private static void Row(string text = "") => ConsoleOutput.WriteLine($"║    {text,-64}║");

    private static void Divider(string title = "")
    {
        if (title.Length > 0)
            Row();

        string label = title.Length == 0 ? "" : $"═══ {title} ";
        ConsoleOutput.WriteLine("╠" + label.PadRight(68, '═') + "╣");
        Row();
    }

    //Aykut Boorkmark 027 - Elle 5 girilebilir, süre dolunca varsayılan 5 seçilir.
    private static string ReadSelection(int seconds)
    {
        if (Console.IsInputRedirected)
        {
            Console.Write("Selection: ");
            return (Console.ReadLine() ?? "0").Trim();
        }

        var timer = Stopwatch.StartNew();
        bool paused = false;
        int lastShown = -1;
        while (seconds > 0)
        {
            int remaining = seconds - (int)timer.Elapsed.TotalSeconds;
            if (remaining <= 0)
            {
                ConsoleOutput.WriteLine($"\rSelection (00 s): {DefaultSelection}");
                return DefaultSelection;
            }

            if (remaining != lastShown)
            {
                string state = paused ? "PAUSED " : "";
                Console.Write($"\rSelection ({state}{remaining:D2} s):        \b\b\b\b\b\b\b");
                lastShown = remaining;
            }

            if (!Console.KeyAvailable)
            {
                Thread.Sleep(50);
                continue;
            }

            var key = Console.ReadKey(intercept: true);
            if (key.Key != ConsoleKey.T)
                return ReadKeys(key);

            paused = !paused;
            if (paused)
                timer.Stop();
            else
                timer.Start();
            lastShown = -1;
        }

        Console.Write("Selection: ");
        return ReadKeys(Console.ReadKey(intercept: true));
    }

    internal static string ReadSubmenuInput()
    {
        if (Console.IsInputRedirected)
            return Console.ReadLine()?.Trim() ?? "0";
        return ReadKeys(Console.ReadKey(intercept: true));
    }

    private static string ReadKeys(ConsoleKeyInfo key)
    {
        var input = new StringBuilder();
        while (true)
        {
            if (key.Key == ConsoleKey.Escape || key.Key == ConsoleKey.Enter)
            {
                ConsoleOutput.WriteLine();
                return key.Key == ConsoleKey.Escape ? "0" : input.ToString().Trim();
            }

            if (key.Key == ConsoleKey.Backspace && input.Length > 0)
            {
                input.Length--;
                Console.Write("\b \b");
            }
            else if (!char.IsControl(key.KeyChar))
            {
                input.Append(key.KeyChar);
                Console.Write(key.KeyChar);
            }

            key = Console.ReadKey(intercept: true);
        }
    }
}
