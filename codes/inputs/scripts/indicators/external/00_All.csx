#load "Shared/Checks.csx"
#load "Shared/QuanTAlib.csx"
#load "Shared/OoplesFinance.csx"
#load "Shared/StockIndicators.csx"
#load "Shared/TaLibStandard.csx"

return Check(("QuanTAlib", RunQuanTAlib), ("OoplesFinance", RunOoplesFinance), ("StockIndicators", RunStockIndicators), ("TaLibStandard", RunTaLibStandard));
