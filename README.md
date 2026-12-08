# MultiShop Mikroservis Projesi 🛍️

MultiShop, .NET 6 üzerinde çalışan mikroservis tabanlı bir e-ticaret projesidir. Projede ASP.NET Core MVC tabanlı müşteri arayüzü, ASP.NET Core Web API ile geliştirilen katalog, indirim, sepet, sipariş ve kargo servisleri ile IdentityServer kimlik sunucusu bulunur.

## 1. Proje Hakkında

Çözüm, mağaza işlevlerini ayrı ASP.NET Core projelerine böler. Katalog verileri MongoDB’de, sepet verileri Redis’te tutulur. Sipariş, kargo, indirim ve kimlik projelerinde SQL Server ile ilgili yapılandırma ve kalıcılık kodları bulunur. `MultiShop.WebUI`, mikroservis API’leriyle HTTP üzerinden haberleşen MVC tabanlı müşteri arayüzüdür. Ürün listeleme ve detayları, sepet ve ödeme akışı, kullanıcı hesabı, sipariş/kargo takibi, mesaj kutusu ve admin ekranları sunar.

### Proje Görselleri 🖼️

`MultiShop.WebUI` içinde ana sayfa, ürün listesi, ürün detayları, sepet ve iletişim ekranları bulunur. Ana sayfada görsel slider, kategoriler, öne çıkan ürünler ve kampanyalar gösterilir. Ürün listesinde fiyat, renk ve beden filtreleri ile sayfalama; ürün detayında ürün görselleri, özellikler ve yorumlar yer alır. Sepette ürün miktarları, kupon alanı ve sipariş özeti; iletişim sayfasında ise iletişim formu ve iletişim bilgileri bulunur. Bu ekranlardaki ortak bölümler (ör. menü, alt bilgi ve ürün kartları) View Component’ler ile tekrar kullanılabilir şekilde hazırlanmıştır.

```text
Müşteri arayüzü
├── Mağaza: ana sayfa, ürün listesi ve ürün detayları
├── Alışveriş: sepet, indirim kuponu ve ödeme adımı
├── Hesap: kayıt, giriş, profil ve sipariş/kargo takibi
└── Yönetim: katalog, kampanya, yorum ve kullanıcı işlemleri
```

<details open>
<summary>🖥️ Müşteri Arayüzü</summary>

| **Ana Sayfa** | **Ürün Listesi** |
|---|---|
| <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/DefaultUI/Home.png" width="480" alt="MultiShop ana sayfası"> | <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/DefaultUI/ProductList.png" width="480" alt="Ürün listesi ve filtreler"> |

| **Ürün Detayı** | **Sepet** |
|---|---|
| <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/DefaultUI/ProductDetail.png" width="480" alt="Ürün detay sayfası"> | <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/DefaultUI/ShoppingCart.png" width="480" alt="Alışveriş sepeti ve sipariş özeti"> |

<p align="center"><strong>İletişim</strong><br><img src="Frontends/MultiShop.WebUI/wwwroot/images/project/DefaultUI/Contact.png" width="720" alt="İletişim formu ve harita"></p>

</details>

## 2. Kullanılan Teknolojiler

### Dil ve Platform

- **C#** — Servis ve uygulamaların geliştirildiği programlama dili.
- **.NET 6** — Çözümdeki projelerin hedef çalışma platformu.

### Web Uygulamaları

- **ASP.NET Core Web API** — Katalog, sepet, indirim, sipariş ve kargo servisleri.
- **ASP.NET Core MVC** — Müşteri arayüzü ve admin sayfaları.

### Kimlik Doğrulama

- **IdentityServer4 / ASP.NET Core Identity** — Kimlik doğrulama, kullanıcı yönetimi ve token üretimi.
- **JWT Bearer Authentication** — API isteklerinde access token doğrulama.

### Veri Tabanları ve Veri Erişimi

- **Microsoft SQL Server (MSSQL)** — IdentityServer, Cargo, Discount ve Order servislerinin ilişkisel veri tabanı.
- **Entity Framework Core** — IdentityServer, Cargo ve Order servislerinde SQL Server veri erişimi. Discount projesinde de EF Core context’i ve migration dosyaları bulunur.
- **Dapper** — Discount servisinin kupon CRUD işlemlerinde SQL sorgularını MSSQL veri tabanında çalıştırır.
- **MongoDB** — Catalog servisi, `MultiShopCatalogDb` veri tabanında kategorileri, ürünleri, ürün detaylarını ve ürün görsellerini ayrı koleksiyonlarda saklar.
- **Redis** — Basket servisi, kullanıcı sepetini `UserId` anahtarıyla JSON olarak saklar; sepeti okuma, güncelleme ve silme işlemlerinde Redis’i kullanır.

### Mesaj ve İşleme Kalıpları

- **CQRS** — Order servisinde veri değiştiren komutlar ile veri okuyan sorgular ayrı handler’larda tanımlanmıştır.
- **MediatR** — Order servisindeki Ordering komut ve sorgularını ilgili handler’lara yönlendirir.

### Geliştirme Araçları

- **Docker** — Redis ve MSSQL veri tabanlarının container’larda çalıştırılması.
- **Portainer** — Yerel geliştirme container’larını oluşturma ve yönetme arayüzü.
- **Swagger** — Web API’leri belgelemek ve endpoint’leri görüntülemek için.
- **AutoMapper** — Catalog servisinde nesne eşleme.
- **Serilog** — IdentityServer konsol loglaması.

Çözümdeki tüm projeler `net6.0` hedef çatısını kullanır. Paket sürümleri ilgili `.csproj` dosyalarında belirtilmiştir.

### Mimari Yaklaşımlar

- **N-Tier Architecture:** Cargo servisi Web API, Business, Data Access, Entity ve DTO katmanlarına ayrılmıştır.
- **Onion Architecture:** Order servisi Domain, Application, Infrastructure ve Presentation projelerine ayrılmıştır.

## 3. Mikroservis Mimarisi

```text
Kimlik ve erişim sağlayıcısı
  └── IdentityServer (IdentityServer4 / ASP.NET Core Identity)
       ├── Kullanıcı kimlik doğrulaması yapar ve access token üretir
       ├── API kaynaklarını ve erişim kapsamlarını tanımlar
       └── SQL Server / EF Core (Docker)

Müşteri arayüzü
  └── Tarayıcı → MultiShop.WebUI (ASP.NET Core MVC)
                   └── HTTP üzerinden mikroservis API'lerini çağırır

Mikroservis API'leri (IdentityServer token'larını doğrular)
  ├── Catalog  ── MongoDB
  ├── Basket   ── Redis (Docker)
  ├── Discount ── SQL Server
  ├── Order    ── SQL Server / EF Core (Docker)
  └── Cargo    ── SQL Server / EF Core (Docker)
```

Şema, servislerin kimlik doğrulama ve veri saklama ilişkilerini özetler. Catalog, Basket, Order, Cargo ve Discount projelerinin appsettings dosyalarında `IdentityServerUrl`, `http://localhost:5001` olarak ayarlanmıştır; API’ler JWT Bearer token’larını bu IdentityServer adresine göre doğrular. API kaynakları ve erişim kapsamları `IdentityServer/MultiShop.IdentityServer/Config.cs` içinde tanımlanmıştır.

## 4. Proje ve Klasör Yapısı

```text
MultiShop.sln
├── Frontends/
│   └── MultiShop.WebUI/                    # MVC müşteri arayüzü ve görünümler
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
| `MultiShop.WebUI` | ASP.NET Core MVC tabanlı müşteri arayüzü; katalog, ürün detayları, sepet, ödeme, iletişim, kullanıcı ve admin ekranları. | Verileri ilgili mikroservis API’lerinden HTTP istemcileriyle alır. |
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

| Container | Host → container portu | Kullanan servis |
|---|---:|---|
| `BasketDb` | `6379:6379` | Basket |
| `IdentityDb` | `1433:1433` | IdentityServer |
| `CargoDb` | `1441:1433` | Cargo |
| `OrderDb` | `1440:1433` | Order |
| `portainer` | `9000:9000`, `8000:8000` | Container yönetim arayüzü |

Redis ve MSSQL container’ları Portainer üzerinden oluşturulup yönetilir. Servislerin beklenen adresleri Redis için `localhost:6379`, Identity SQL Server için `localhost:1433`, Cargo SQL Server için `localhost:1441` ve Order SQL Server için `localhost:1440` şeklindedir. SQL Server container’larının `1433` portu host tarafında farklı portlara yayınlanır.

Proje dizininde Dockerfile veya Compose manifesti bulunmadığından uygulama container’larını ya da bağımlılık container’larını başlatan bir `docker compose up` yapılandırması sağlanmamıştır. Container’ların Docker’da çalışır durumda olması tek başına veri tabanı şemalarının oluşturulduğunu garanti etmez; ilgili servislerin bağlantı ve migration ayarları da hazır olmalıdır. Catalog’un `localhost:27017` adresinde beklediği MongoDB, mevcut container listesinde yer almamaktadır ve ayrıca çalıştırılmalıdır.

## 8. Authentication ve JWT 🔐

IdentityServer, IdentityServer4 ve ASP.NET Core Identity üzerine kuruludur. `Config.cs`; Catalog, Discount, Order, Cargo, Basket ve IdentityServer yerel API’si için API kaynakları ve kapsamlar tanımlar. Ayrıca client credentials veya resource owner password grant türlerini kullanan visitor, manager ve admin istemcileri yapılandırır.

Catalog, Basket, Cargo, Discount ve Order projeleri appsettings dosyalarındaki `IdentityServerUrl` (`http://localhost:5001`) üzerinden JWT Bearer doğrulaması yapar ve authentication/authorization middleware’lerini etkinleştirir. Bazı controller’larda `[Authorize]` vardır; Basket tüm controller istekleri için giriş yapmış kullanıcı politikası uygular. Catalog kategori/ürün, Cargo, Discount ve Order CRUD controller’ları yetkilendirme gerektirir. Mevcut kaynakta Catalog ürün detayı ve görsel controller’larında `[Authorize]` yoktur. Kullanıcı kaydı `POST /api/Registers` üzerinden yapılır ve bu endpoint IdentityServer yerel API politikasıyla korunur.

`MultiShop.WebUI`, giriş yapan kullanıcılar için cookie tabanlı oturum yönetimi kullanır ve API çağrılarına JWT Bearer token ekleyen `ResourceOwnerPasswordTokenHandler` ile `ClientCredentialTokenHandler` delegating handler’larını yapılandırır. Kullanıcıya bağlı çağrılarda kullanıcı token’ı, katalog gibi çağrılarda client credentials token’ı kullanılır. İstemci ve servis adresleri WebUI ayarlarından okunur. Grant ayarları ve sabit geliştirme sırları üretime hazır bir gizli bilgi yönetimi çözümü değildir; gizli değerleri üretim yapılandırmalarına veya dokümantasyona kopyalamayın.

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
