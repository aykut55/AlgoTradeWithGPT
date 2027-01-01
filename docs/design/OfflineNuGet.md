# Çevrimdışı NuGet

Windows üzerinde .NET 10 SDK ve Windows masaüstü hedefleme paketleri gerekir. SDK 10.0.102 ile doğrulandı. Kaynak kodla birlikte kökteki NuGet.config ve codes/external/NuGet altındaki .nupkg arşivleri taşınır. codes/external/Indicators altındaki Git kopyaları isteğe bağlıdır.

## Yeni bir Windows bilgisayarda ilk kurulum

1. İnternet erişimi olan bilgisayarda hedef Windows mimarisine uygun .NET 10 SDK çevrimdışı yükleyicisini hazırlayın. Hedefte SDK zaten kuruluysa PowerShell üzerinden `dotnet --list-sdks` ile 10.0 sürümünü kontrol edin. Yalnızca Runtime kurulumu derleme için yeterli değildir.
2. Depoyu kök diziniyle taşıyın. NuGet.config ile codes/external/NuGet aynı dizin düzeninde kalmalıdır. İlk pakette 54 arşiv vardır. Git üzerinden taşınacaksa arşivlerin commit içinde bulunduğunu kontrol edin.
3. Hedefte SDK'yı kurun ve PowerShell'i NuGet.config dosyasının bulunduğu proje kökünde açın. Aşağıdaki komutlarla geri yükleme ve derlemeyi yapın.
4. Derleme başarılı olunca aynı dizinde `dotnet run --project codes/AlgoTrade.Console -c Release --no-build` komutunu kullanın. Visual Studio kullanıyorsanız codes/AlgoTrade.sln çözümünü açıp AlgoTrade.Console başlangıç projesiyle F5'e basabilirsiniz.
5. Etkileşimli menüde [20] veya [8] → [2] → [1] ile dört gösterge örneğini çalıştırın. Sabit örnek veride 4/4 beklenir. Gerçek piyasa koşumları için veri dosyalarını ve AppConfig.json içindeki yolları ayrıca kontrol edin.

[Gösterge paketlerinin sürümleri ve kaynak revizyonları](ExternalIndicators.md#kaynak-revizyonları)

## Kök dizinde derleme

~~~powershell
dotnet restore codes/AlgoTrade.sln --configfile NuGet.config --no-http-cache
dotnet build codes/AlgoTrade.sln -c Release --no-restore
~~~

Visual Studio da çözümü açarken bu yerel kaynağı kullanır. Makinenin genel NuGet ayarları değişmez. Piyasa verileri, tarayıcı, Python, Lua ve C++ araçları ayrıca sağlanır.

## Paket güncelleme

İnternete bağlı makinede proje dosyasındaki paket başvurusunu güncelledikten sonra kök dizinde şu komut çalıştırılır.

~~~powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\codes\UpdateOfflineNuGet.ps1
~~~

Betik tek seferlik nuget.org kaynağıyla çözümü geri yükler. -Source ile farklı bir kaynak verilebilir. Her projenin obj/project.assets.json dosyasındaki doğrudan ve dolaylı paketler toplanır. Arşivlerin SHA-512 özetleri önbellekteki .sha512 kayıtlarıyla karşılaştırılır. Var olan arşivler değiştirilmez. Kullanılmayanlar uyarı olarak listelenir. Yeni arşivler proje değişiklikleriyle birlikte taşınır.

Bağımsız doğrulama için NUGET_PACKAGES ortam değişkeni yalnızca test sürecinde boş bir dizine yönlendirilir ve derleme adımları ayrı kopyada çalıştırılır.

## Geri dönüş

Kökteki NuGet.config, codes/external/NuGet dizini, codes/UpdateOfflineNuGet.ps1 ve bu belge kaldırılabilir. Harici gösterge örnekleri ve PackageReference kayıtları korunur. Sonraki geri yüklemede makinenin NuGet ayarları geçerli olur.
