# MultiShop Mikroservis Projesi 🛍️

MultiShop, çevrimiçi mağaza işlevlerini ayrı ASP.NET Core uygulama ve API projelerine ayıran bir .NET 6 çözümüdür. Proje dizininde sunucu tarafında çalışan bir MVC arayüzü, IdentityServer4 kimlik sunucusu ve katalog, indirim, sepet, sipariş ve kargo işlevleri için API’ler bulunur.

MultiShop servisleri yerel geliştirme ortamında Docker container’larında çalışan veri tabanı servislerine bağlanır. Redis, Identity, Cargo ve Order için kullanılan container adları ve port eşlemeleri aşağıdaki Docker bölümünde verilmiştir. Catalog servisi ayrıca MongoDB gerektirir.

## 1. Proje Hakkında

Çözüm, mağaza işlevlerini ayrı ASP.NET Core projelerine böler. Katalog verileri MongoDB’de, sepet verileri Redis’te tutulur. Sipariş, kargo, indirim ve kimlik projelerinde SQL Server ile ilgili yapılandırma ve kalıcılık kodları bulunur. `MultiShop.WebUI`, ana sayfa ve gizlilik sayfası içeren bir MVC uygulamasıdır.

Kaynak kodda API Gateway, mesaj aracısı, ortak bir dağıtım manifesti veya arayüz ile servislerin entegrasyonunu sağlayan kod bulunmamaktadır. Bu nedenle uygulamalar ayrı ayrı yapılandırılıp çalıştırılır.

## 2. Kullanılan Teknolojiler

- **C# / .NET 6 / ASP.NET Core** — Web API’ler, MVC arayüzü ve servislerin çalıştırılması.
- **IdentityServer4 ve ASP.NET Core Identity** — OAuth 2.0/OpenID Connect kimlik sağlayıcısı ve kullanıcı yönetimi.
- **JWT Bearer Authentication** — Kimlik sunucusuna bağlı API’lerde token doğrulama.
- **MongoDB.Driver / MongoDB.Bson** — Katalog verilerinin saklanması.
- **StackExchange.Redis** — Sepet verilerinin saklanması.
- **Entity Framework Core 6 ve SQL Server sağlayıcısı** — Sipariş, kargo, indirim ve kimlik projelerinde ilişkisel veri erişimi.
- **Dapper** — İndirim projesinde paket olarak kullanılır; mevcut `DapperContext` sınıfı ayrıca EF Core `DbContext` sınıfından türemekte ve SQL Server yapılandırmaktadır.
- **MediatR** — Sipariş uygulamasında komut/sorgu işlemleri.
- **AutoMapper** — Katalog nesneleri arasında eşleme.
- **Swashbuckle / Swagger** — API projelerinde API dokümantasyonu.
- **Serilog** — IdentityServer’da konsol loglaması.
- **Razor / ASP.NET Core MVC** — Web arayüzü ve IdentityServer sayfaları.

Çözümdeki tüm projeler `net6.0` hedef çatısını kullanır. Paket sürümleri ilgili `.csproj` dosyalarında belirtilmiştir.

## 3. Mikroservis Mimarisi

```text
Tarayıcı
  ├── MultiShop.WebUI (ASP.NET Core MVC)
  └── IdentityServer (IdentityServer4 / ASP.NET Core Identity)
          └── Tanımlı API kaynakları ve kapsamlar için token üretir

API'ler
  ├── Catalog  ── MongoDB
  ├── Basket   ── Redis
  ├── Discount ── SQL Server yapılandırması
  ├── Order    ── SQL Server / EF Core
  └── Cargo    ── SQL Server / EF Core
```

Şema, kodda görülen kimlik doğrulama ve veri saklama ilişkilerini gösterir; zorunlu bir ağ topolojisi tanımlamaz. Proje dizininde orkestrasyon veya gateway yapılandırması yoktur. Catalog, Basket, Order, Cargo ve Discount projelerinin appsettings dosyalarında `IdentityServerUrl`, `http://localhost:5001` olarak ayarlanmıştır; bu API’ler JWT Bearer doğrulamasında IdentityServer’ı otorite olarak kullanır. API kaynakları ve kapsamlar `IdentityServer/MultiShop.IdentityServer/Config.cs` içinde tanımlanmıştır.

## 4. Proje ve Klasör Yapısı

```text
MultiShop.sln
├── Frontends/
│   └── MultiShop.WebUI/                    # MVC web arayüzü ve görünümler
├── IdentityServer/
│   └── MultiShop.IdentityServer/           # IdentityServer4, Identity UI, kayıt API'si
└── Services/
    ├── Basket/MultiShop.Basket/             # Redis kullanan sepet API'si
    ├── Cargo/
    │   ├── MultiShop.Cargo.WebApi/          # Kargo API'si
    │   ├── MultiShop.Cargo.BusinessLayer/   # İş ve servis işlemleri
    │   ├── MultiShop.Cargo.DataAccessLayer/ # EF Core context ve repository'ler
    │   ├── MultiShop.Cargo.EntityLayer/     # Kargo varlıkları
    │   └── MultiShop.Cargo.DtoLayer/        # İstek ve güncelleme DTO'ları
    ├── Catalog/MultiShop.Catalog/           # MongoDB kullanan katalog API'si
    ├── Discount/MultiShop.Discount/         # Kupon API'si ve veri erişimi
    └── Order/
        ├── Core/MultiShop.Order.Domain/     # Sipariş alan modeli varlıkları
        ├── Core/MultiShop.Order.Application/ # CQRS işleyicileri ve uygulama servisleri
        ├── Infrastructure/MultiShop.Order.Persistence/ # EF Core context ve migration'lar
        └── Presentation/MultiShop.Order.WebApi/ # Sipariş HTTP API'si
```

Her çalıştırılabilir projede kendi `Program.cs`, `appsettings*.json` ve `Properties/launchSettings.json` dosyaları bulunur. IdentityServer ayrıca `Startup.cs` kullanır. Cargo, Discount, IdentityServer ve Order kalıcılık projelerinde EF Core migration dosyaları vardır.

## 5. Mikroservislerin Görevleri

| Proje | Görev | Başlıca veri alanları |
|---|---|---|
| `MultiShop.WebUI` | Ana sayfa ve gizlilik görünümü içeren ASP.NET Core MVC arayüzü. | Bu projede veri tabanı yapılandırması yoktur. |
| `MultiShop.IdentityServer` | Kullanıcı kimliği, giriş/onay arayüzü, token üretimi, istemci/API kaynak yapılandırması ve kullanıcı kayıt endpoint’i. | ASP.NET Core Identity ve SQL Server yapılandırması. |
| `MultiShop.Catalog` | Kategoriler, ürünler, ürün detayları ve ürün görselleri. | MongoDB koleksiyonları. |
| `MultiShop.Basket` | Giriş yapmış kullanıcının sepetini okuma, kaydetme ve silme. | Redis. |
| `MultiShop.Discount` | İndirim kuponları üzerinde CRUD işlemleri. | SQL Server bağlantı yapılandırması; servis `DapperContext` kullanır. |
| `MultiShop.Order.WebApi` | Adresler, sipariş detayları ve siparişler; CQRS/MediatR işleyicileri Application projesindedir. | EF Core / SQL Server. |
| `MultiShop.Cargo.WebApi` | Kargo şirketleri, müşterileri, detayları ve operasyonları. | EF Core / SQL Server kullanan Cargo veri katmanı. |

## 6. Veritabanı ve Redis Kullanımı

### MongoDB 🍃

Catalog servisleri `Services/Catalog/MultiShop.Catalog/appsettings.json` içindeki `DatabaseSettings` bölümünü kullanarak `MongoClient` oluşturur. Veri tabanı adı `MultiShopCatalogDb`, koleksiyon adları `Categories`, `Products`, `ProductDetails` ve `ProductImages` olarak yapılandırılmıştır. Yerel bağlantı adresi `mongodb://localhost:27017` şeklindedir.

### Redis 🟥

Basket, appsettings dosyasındaki `RedisSettings:Host` ve `RedisSettings:Port` değerlerini okur. Varsayılan değerler `localhost` ve `6379`’dur. `RedisService`, StackExchange.Redis kullanır; sepet kayıtları kullanıcı kimliğine göre tutulur.

### SQL Server 🗄️

- **IdentityServer:** `DefaultConnection`, `localhost:1433` üzerindeki `MultiShopIdentityDb` veri tabanını gösterir. `Startup.cs`, EF Core SQL Server sağlayıcısını yapılandırır.
- **Cargo:** `CargoContext`, SQL Server’a `localhost:1441` üzerinden ve `MultiShopCargoDb` veri tabanına bağlanacak şekilde kod içine sabitlenmiştir.
- **Order:** `OrderContext`, `localhost:1440` adresini kullanır; kaynakta belirtilen veri tabanı adı `MultiShopDiscountDb`’dir.
- **Discount:** `appsettings.json` ve `DapperContext`, `MultiShopDiscountDb` için makineye özel sunucu adı ve Windows entegre güvenlik ayarı kullanır.

Bağlantı ayarları projeler arasında aynı biçimde yönetilmemektedir: Cargo ve Order bağlantıları kod içine sabitlenmiştir; Discount ayarı makineye özeldir. Bu servisleri kendi ortamınızda çalıştırmadan önce ilgili ayarları kontrol edip uyarlayın. Kaynakta bulunan geliştirme kimlik bilgilerini üretim ortamında kullanmayın. IdentityServer’da seed modu bulunsa da seed kodu SQLite, normal `Startup.cs` ise SQL Server yapılandırır; bu yolu kullanmadan önce `SeedData.cs` ve `Startup.cs` dosyalarını inceleyin.

## 7. Docker ve Container Yapılandırması 🐳

Yerel geliştirme ortamında Redis ve SQL Server, Docker container’ları üzerinden sağlanır. Uygulamalar bu servislerin host üzerindeki yayınlanmış portlarına bağlanır. Aşağıdaki container adları ve portlar geliştirme ortamındaki yapılandırmayı gösterir:

| Container | İmaj | Host → container portu | Kullanan servis |
|---|---|---:|---|
| `BasketDb` | `redis:latest` | `6379:6379` | Basket |
| `IdentityDb` | `mcr.microsoft.com/mssql/server:2019-latest` | `1433:1433` | IdentityServer |
| `CargoDb` | `mcr.microsoft.com/mssql/server:2019-latest` | `1441:1433` | Cargo |
| `OrderDb` | `mcr.microsoft.com/mssql/server:2019-latest` | `1440:1433` | Order |
| `portainer` | `portainer/portainer-ce` | `9000:9000`, `8000:8000` | Container yönetim arayüzü |

Container’lar Docker Desktop veya Portainer üzerinden yönetilebilir. Servislerin beklenen adresleri Redis için `localhost:6379`, Identity SQL Server için `localhost:1433`, Cargo SQL Server için `localhost:1441` ve Order SQL Server için `localhost:1440` şeklindedir. SQL Server container’larının `1433` portu host tarafında farklı portlara yayınlanır.

Proje dizininde Dockerfile veya Compose manifesti bulunmadığından uygulama container’larını ya da bağımlılık container’larını başlatan bir `docker compose up` yapılandırması sağlanmamıştır. Container’ların Docker’da çalışır durumda olması tek başına veri tabanı şemalarının oluşturulduğunu garanti etmez; ilgili servislerin bağlantı ve migration ayarları da hazır olmalıdır. Catalog’un `localhost:27017` adresinde beklediği MongoDB, mevcut container listesinde yer almamaktadır ve ayrıca çalıştırılmalıdır.

## 8. Authentication ve JWT 🔐

IdentityServer, IdentityServer4 ve ASP.NET Core Identity üzerine kuruludur. `Config.cs`; Catalog, Discount, Order, Cargo, Basket ve IdentityServer yerel API’si için API kaynakları ve kapsamlar tanımlar. Ayrıca client credentials veya resource owner password grant türlerini kullanan visitor, manager ve admin istemcileri yapılandırır.

Catalog, Basket, Cargo, Discount ve Order projeleri appsettings dosyalarındaki `IdentityServerUrl` (`http://localhost:5001`) üzerinden JWT Bearer doğrulaması yapar ve authentication/authorization middleware’lerini etkinleştirir. Bazı controller’larda `[Authorize]` vardır; Basket tüm controller istekleri için giriş yapmış kullanıcı politikası uygular. Catalog kategori/ürün, Cargo, Discount ve Order CRUD controller’ları yetkilendirme gerektirir. Mevcut kaynakta Catalog ürün detayı ve görsel controller’larında `[Authorize]` yoktur. Kullanıcı kaydı `POST /api/Registers` üzerinden yapılır ve bu endpoint IdentityServer yerel API politikasıyla korunur.

`MultiShop.WebUI` içinde bir frontend kimlik doğrulama istemcisi veya gateway uygulaması bulunmamaktadır. Grant ayarları ve sabit geliştirme sırları üretime hazır bir gizli bilgi yönetimi çözümü değildir. Gizli değerleri üretim yapılandırmalarına veya dokümantasyona kopyalamayın.

## 9. Projenin Kurulum ve Çalıştırma Adımları

### Gereksinimler

- .NET 6 SDK
- Visual Studio 2022 veya .NET destekleyen başka bir geliştirme ortamı (isteğe bağlı)
- Catalog için MongoDB, Basket için Redis ve ilişkisel servisler için SQL Server örnekleri

Bağımlılık container’larını başlatın ve her servisin yapılandırmasındaki adreslerden erişilebilir olduklarını doğrulayın. Redis ve SQL Server container portları için yukarıdaki Docker tablosuna bakın. Catalog için ayrıca `localhost:27017` adresinde MongoDB çalıştırın. Discount SQL Server sunucusu mevcut makineye özeldir; Cargo ve Order bağlantıları kod içine sabitlenmiştir. Farklı bir makinede çalıştırırken bu ayarları uyarlayın.

### Paketleri geri yükleme ve derleme

Proje kök dizininde:

```bash
dotnet restore MultiShop.sln
dotnet build MultiShop.sln
```

### Projeleri çalıştırma

Her uygulamayı ayrı bir terminalde çalıştırın. Komutlar çözümdeki proje yollarını kullanır:

```bash
dotnet run --project IdentityServer/MultiShop.IdentityServer
dotnet run --project Services/Catalog/MultiShop.Catalog
dotnet run --project Services/Discount/MultiShop.Discount
dotnet run --project Services/Order/Presentation/MultiShop.Order.WebApi
dotnet run --project Services/Cargo/MultiShop.Cargo.WebApi
dotnet run --project Services/Basket/MultiShop.Basket
dotnet run --project Frontends/MultiShop.WebUI
```

Launch profillerinde geliştirme adresleri tanımlıdır. IdentityServer `http://localhost:5001` adresini kullanır. API profillerinin HTTPS adresleri Catalog için `https://localhost:7070`, Discount için `https://localhost:7071`, Order için `https://localhost:7072`, Cargo için `https://localhost:7073` ve Basket için `https://localhost:7074` şeklindedir. WebUI HTTPS profili `https://localhost:7197`, HTTP profili `http://localhost:5100` adresindedir. Başka bir launch profili seçiliyse kullanılan adres değişebilir.

Catalog, Discount, Order, Cargo ve Basket API’lerinde Swagger yalnızca Development ortamında etkinleştirilir. İlgili API adresinin sonuna `/swagger` ekleyerek açabilirsiniz. WebUI projesinde Swagger yapılandırması yoktur.

## 10. API Endpoint Bilgileri

Özel route belirtilmedikçe controller’lar `[Route("api/[controller]")]` kullanır. CRUD istek gövdeleri ilgili action’ın kabul ettiği DTO veya command türündedir. Order ve Cargo action’larında uygun yerlerde sayısal kimlikler, Catalog’da MongoDB string kimlikleri kullanılır. Aşağıdaki endpoint’ler controller route ve HTTP özniteliklerinden çıkarılmıştır.

### Catalog — `https://localhost:7070`

| Endpoint | İşlemler |
|---|---|
| `/api/Categories` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/Products` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/ProductDetails` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` ve `GET /GetProductDetailByProductId/{id}` |
| `/api/ProductImages` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` ve `GET /ProductImagesByProductId/{id}` |

Kategori ve ürün controller’ları kimlik doğrulama gerektirir. Ürün detayı ve görsel controller’larında mevcut kaynakta `[Authorize]` tanımlanmamıştır.

### Discount — `https://localhost:7071`

| Endpoint | İşlemler |
|---|---|
| `/api/Discounts` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |

Controller `[Authorize]` ile korunmaktadır.

### Order — `https://localhost:7072`

| Endpoint | İşlemler |
|---|---|
| `/api/Addresses` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/OrderDetails` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/Orderings` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |

Üç controller da kimlik doğrulama gerektirir.

### Cargo — `https://localhost:7073`

| Endpoint | İşlemler |
|---|---|
| `/api/CargoCompanies` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/CargoCustomers` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/CargoDetails` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/CargoOperations` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |

Dört controller da kimlik doğrulama gerektirir.

### Basket — `https://localhost:7074`

| Endpoint | İşlem |
|---|---|
| `/api/Baskets` | `GET`: kullanıcının sepetini getirir; `POST`: sepeti kaydeder; `DELETE`: kullanıcının sepetini siler |

Basket tüm isteklerde kimliği doğrulanmış kullanıcı ister ve kullanıcı ID’sini token claim’lerinden alır.

### IdentityServer kullanıcı kaydı — `http://localhost:5001`

| Endpoint | İşlem |
|---|---|
| `/api/Registers` | `POST`: kullanıcı kaydı oluşturur; IdentityServer local API scope/policy gerektirir |

IdentityServer ayrıca etkileşimli kimlik doğrulama ve onay sayfaları sunar. Proje dizininde bunlar ayrı, sürümlenmiş bir REST API olarak tanımlanmamıştır. İstek alanları ve yanıt davranışları için ilgili controller/DTO dosyalarına veya her API’nin Development Swagger dokümantasyonuna bakın.



