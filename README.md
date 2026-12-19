# MultiShop Mikroservis Projesi 🛍️

MultiShop, .NET 6 üzerinde çalışan mikroservis tabanlı bir e-ticaret projesidir. ASP.NET Core MVC müşteri arayüzü ve IdentityServer4 kimlik sunucusunun yanında Catalog, Basket, Discount, Order, Cargo ve Comment API’lerini içerir. Servis API’leri için Ocelot tabanlı bir API Gateway yapılandırılmıştır.

## 1. Proje Hakkında

Çözüm, e-ticaret işlevlerini ayrı ASP.NET Core projelerine böler. Catalog verileri MongoDB’de; Basket sepet kayıtları Redis’te; IdentityServer, Order, Cargo, Discount ve Comment verileri SQL Server’da tutulur. `MultiShop.OcelotGateway`, API isteklerini yapılandırılmış servis rotalarına yönlendirir. WebUI’de Catalog, Basket, Comment ve Contact için Ocelot kullanan servis istemcileri vardır. Gateway’e taşıma aşamalı sürer; bazı eski ekran ve işlemler hâlâ doğrudan servis adreslerine çağrı yapar.

### Proje Görselleri 🖼️

`MultiShop.WebUI` içinde ana sayfa, ürün listesi, ürün detayları, sepet ve iletişim ekranları bulunur. Ana sayfa, ürün listesi ve detaylar Catalog API verileriyle dinamik oluşturulur; ürün görselleri ve ürün yorumları da servislerden alınır. Giriş yapan müşterinin sepeti Basket API üzerinden okunur, güncellenir ve Redis’te kullanıcı kimliğiyle saklanır. Kupon kodu Discount API’ye gönderilir; sepet özeti ürün toplamını ve mevcut arayüzdeki sabit %10 KDV hesabını gösterir. Kupon oranı henüz sepet toplamına uygulanmaz. Sayfalardaki menü, alt bilgi ve katalog alanları View Component’lerle oluşturulmuştur.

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

<details open>
<summary>🛠️ Admin Paneli</summary>

| **Kategoriler** | **Ürünler** |
|---|---|
| <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/AdminUI/kategoriler.png" width="480" alt="Admin kategori yönetimi"> | <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/AdminUI/urunler.png" width="480" alt="Admin ürün yönetimi"> |

| **Markalar** | **Slider Görselleri** |
|---|---|
| <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/AdminUI/markalar.png" width="480" alt="Admin marka yönetimi"> | <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/AdminUI/slideronecikan.png" width="480" alt="Admin slider görsel yönetimi"> |

| **Öne Çıkan Alanlar** | **Özel Teklifler** |
|---|---|
| <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/AdminUI/onecikanlar.png" width="480" alt="Admin öne çıkan alan yönetimi"> | <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/AdminUI/ozelteklifler.png" width="480" alt="Admin özel teklif yönetimi"> |

<p align="center"><strong>İndirim Teklifleri</strong><br><img src="Frontends/MultiShop.WebUI/wwwroot/images/project/AdminUI/indirimteklifleri.png" width="720" alt="Admin indirim teklifi yönetimi"></p>

</details>

## 2. Kullanılan Teknolojiler

### Dil ve Platform

- **C#** — Servis ve uygulamaların geliştirildiği programlama dili.
- **.NET 6** — Çözümdeki projelerin hedef çalışma platformu.

### Web Uygulamaları

- **ASP.NET Core Web API** — Catalog, Basket, Discount, Order, Cargo ve Comment servisleri. Payment ve Images projeleri çözümde bulunur; mevcut içerikleri temel şablon seviyesindedir.
- **ASP.NET Core MVC** — Müşteri arayüzü ve admin sayfaları.
- **Ocelot API Gateway** — API isteklerini servis bazlı rotalara yönlendirir; rotalarda JWT ve kapsam doğrulaması yapılandırılmıştır.

### Kimlik Doğrulama

- **IdentityServer4 / ASP.NET Core Identity** — Kimlik doğrulama, kullanıcı yönetimi ve token üretimi.
- **JWT Bearer Authentication** — API isteklerinde access token doğrulama.

### Veri Tabanları ve Veri Erişimi

- **Microsoft SQL Server (MSSQL)** — IdentityServer, Cargo, Discount, Order ve Comment servislerinin ilişkisel veri tabanı.
- **Entity Framework Core** — IdentityServer, Cargo, Order ve Comment servislerinde SQL Server veri erişimi. Discount projesinde EF Core context’i ve migration dosyaları da bulunur.
- **Dapper** — Discount servisinin kupon CRUD işlemlerinde SQL sorgularını MSSQL veri tabanında çalıştırır.
- **MongoDB** — Catalog servisi, `MultiShopCatalogDb` veri tabanında kategori, ürün, ürün detayı, ürün görseli, marka, özellik, slider ve teklif verilerini ayrı koleksiyonlarda saklar.
- **Redis** — Basket servisi, kullanıcı sepetini `UserId` anahtarıyla JSON olarak saklar; sepeti okuma, güncelleme ve silme işlemlerinde Redis’i kullanır.

### Mesaj ve İşleme Kalıpları

- **CQRS** — Order servisinde veri değiştiren komutlar ile veri okuyan sorgular ayrı handler’larda tanımlanmıştır.
- **MediatR** — Order servisindeki Ordering komut ve sorgularını ilgili handler’lara yönlendirir.

### Geliştirme Araçları

- **Docker** — Redis ve MSSQL veri tabanlarının container’larda çalıştırılması.
- **Portainer** — Yerel geliştirme container’larını oluşturma ve yönetme arayüzü.
- **Ocelot** — Servis rotaları ve JWT kapsam denetimleri için API Gateway altyapısı.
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
                   ├── Typed servis istemcileri → Ocelot Gateway (http://localhost:5000)
                   │                              ├── Catalog (Contact dahil), Basket
                   │                              ├── Comment
                   │                              └── Discount (çağrı kodunda doğrudan servis adresi kullanılıyor)
                   └── Taşınma aşamasındaki bazı eski çağrılar → doğrudan API adresleri

API Gateway
  └── MultiShop.OcelotGateway
       ├── /services/catalog/*  → Catalog
       ├── /services/comment/*  → Comment
       ├── /services/discount/* → Discount
       ├── /services/basket/*   → Basket
       ├── /services/order/*    → Order
       ├── /services/cargo/*    → Cargo
       ├── /services/payment/*  → Payment
       └── /services/images/*   → Images

API servisleri (servis ve route yapılandırmasına göre yetki denetimi)
  ├── Catalog  ── MongoDB
  ├── Basket   ── Redis (Docker)
  ├── Discount ── SQL Server
  ├── Order    ── SQL Server / EF Core (Docker)
  ├── Cargo    ── SQL Server / EF Core (Docker)
  └── Comment  ── SQL Server / EF Core (Docker)
```

Ocelot servisleri başlatmaz; API Gateway ve arka uç servisleri ayrı uygulamalar olarak çalıştırılır. Gateway’in taban adresi `http://localhost:5000`, IdentityServer adresi `http://localhost:5001` şeklindedir. Ocelot rotaları `ApiGateway/MultiShop.OcelotGateway/Ocelot.json` içinde tanımlanır. Gateway rotaları JWT Bearer doğrulaması ve servise göre izin verilen kapsamları kullanır. WebUI’de Catalog (Contact endpoint’leri dahil), Basket ve Comment için Ocelot tabanlı servis istemcileri devrededir. Geçiş tamamlanmamıştır: bazı controller işlemleri doğrudan API adresi kullanır; Discount istemcisi Ocelot taban adresiyle kaydedilmiş olsa da çağrı kodu mutlak `localhost:7071` adresine gider.

## 4. Proje ve Klasör Yapısı

```text
MultiShop.sln
├── ApiGateway/
│   └── MultiShop.OcelotGateway/             # Ocelot API Gateway ve servis rotaları
├── Frontends/
│   └── MultiShop.WebUI/                    # MVC müşteri arayüzü, Admin Area ve View Component'ler
├── IdentityServer/
│   └── MultiShop.IdentityServer/           # IdentityServer4, Identity UI, kayıt API'si
└── Services/
    ├── Basket/MultiShop.Basket/             # Redis kullanan sepet API'si
    ├── Comment/MultiShop.Comment/           # Yorum API'si ve EF Core / SQL Server
    ├── Cargo/
    │   ├── MultiShop.Cargo.WebApi/          # Kargo API'si
    │   ├── MultiShop.Cargo.BusinessLayer/   # İş ve servis işlemleri
    │   ├── MultiShop.Cargo.DataAccessLayer/ # EF Core context ve repository'ler
    │   ├── MultiShop.Cargo.EntityLayer/     # Kargo varlıkları
    │   └── MultiShop.Cargo.DtoLayer/        # İstek ve güncelleme DTO'ları
    ├── Catalog/MultiShop.Catalog/           # MongoDB kullanan katalog API'si
    ├── Discount/MultiShop.Discount/         # Kupon API'si ve veri erişimi
    ├── Images/MultiShop.Images/             # Temel ASP.NET Core şablon projesi
    ├── Payment/MultiShop.Payment/           # Temel ASP.NET Core şablon projesi
    └── Order/
        ├── Core/MultiShop.Order.Domain/     # Sipariş alan modeli varlıkları
        ├── Core/MultiShop.Order.Application/ # CQRS işleyicileri ve uygulama servisleri
        ├── Infrastructure/MultiShop.Order.Persistence/ # EF Core context ve migration'lar
        └── Presentation/MultiShop.Order.WebApi/ # Sipariş HTTP API'si
```

Her çalıştırılabilir projede kendi `Program.cs`, `appsettings*.json` ve `Properties/launchSettings.json` dosyaları bulunur. IdentityServer ayrıca `Startup.cs` kullanır. Cargo, Comment, Discount, IdentityServer ve Order kalıcılık projelerinde EF Core migration dosyaları vardır.

## 5. Mikroservislerin Görevleri

| Proje | Görev | Başlıca veri alanları |
|---|---|---|
| `MultiShop.WebUI` | ASP.NET Core MVC müşteri ve admin arayüzü; dinamik katalog, ürün detayları/görselleri, yorumlar, iletişim ve sepet akışı. | Catalog, Basket, Comment ve Contact servis istemcileri Ocelot rotalarını kullanır; tüm UI çağrıları henüz Gateway’e taşınmamıştır. |
| `MultiShop.IdentityServer` | Kullanıcı kimliği, giriş/onay arayüzü, token üretimi, istemci/API kaynak yapılandırması ve kullanıcı kayıt endpoint’i. | ASP.NET Core Identity ve SQL Server yapılandırması. |
| `MultiShop.Catalog` | Kategoriler, ürünler, ürün detayları/görselleri, markalar, özellikler, slider ve teklif verileri. | MongoDB koleksiyonları. |
| `MultiShop.Basket` | Giriş yapmış kullanıcının sepetini kullanıcı kimliğine göre okuma ve kaydetme; UI ürün ekleme/çıkarma akışı. | Redis. |
| `MultiShop.Discount` | Kupon CRUD işlemleri ve koda göre kupon bilgisi sorgulama. | SQL Server bağlantı yapılandırması; servis `DapperContext` kullanır. |
| `MultiShop.Order.WebApi` | Adresler, sipariş detayları ve siparişler; CQRS/MediatR işleyicileri Application projesindedir. | EF Core / SQL Server. |
| `MultiShop.Cargo.WebApi` | Kargo şirketleri, müşterileri, detayları ve operasyonları. | EF Core / SQL Server kullanan Cargo veri katmanı. |
| `MultiShop.Comment` | Ürün yorumlarını listeleme, ürüne göre sorgulama, ekleme, güncelleme ve silme. | EF Core / SQL Server; `CommentDb` container’ı için yerel bağlantı `localhost:1442`. |
| `MultiShop.OcelotGateway` | Servis API isteklerini Ocelot rotalarına göre yönlendirir ve JWT/kapsam denetimi uygular. | Servis rotaları `Ocelot.json`, IdentityServer adresi `appsettings.json` içinde yapılandırılmıştır. |
| `MultiShop.Payment`, `MultiShop.Images` | Çözümde bulunan temel ASP.NET Core projeleri. | Şu an iş alanına özgü endpoint veya servis işlemleri uygulanmış görünmüyor. |

## 6. Veritabanı ve Redis Kullanımı

### MongoDB 🍃

Catalog servisleri `Services/Catalog/MultiShop.Catalog/appsettings.json` içindeki `DatabaseSettings` bölümünü kullanarak `MongoClient` oluşturur. Veri tabanı adı `MultiShopCatalogDb`; koleksiyonlar `Categories`, `Products`, `ProductDetails`, `ProductImages`, `Brands`, `Features`, `FeatureSliders`, `OfferDiscounts` ve `SpecialOffers` olarak yapılandırılmıştır. Yerel bağlantı adresi `mongodb://localhost:27017` şeklindedir.

### Redis 🟥

Basket, appsettings dosyasındaki `RedisSettings:Host` ve `RedisSettings:Port` değerlerini okur. Varsayılan değerler `localhost` ve `6379`’dur. `RedisService`, StackExchange.Redis kullanır; sepet kayıtları kullanıcı kimliğine göre tutulur.

### SQL Server 🗄️

- **IdentityServer:** `DefaultConnection`, `localhost:1433` üzerindeki `MultiShopIdentityDb` veri tabanını gösterir. `Startup.cs`, EF Core SQL Server sağlayıcısını yapılandırır.
- **Cargo:** `CargoContext`, SQL Server’a `localhost:1441` üzerinden ve `MultiShopCargoDb` veri tabanına bağlanacak şekilde kod içine sabitlenmiştir.
- **Order:** `OrderContext`, `localhost:1440` adresini kullanır; kaynakta belirtilen veri tabanı adı `MultiShopDiscountDb`’dir.
- **Comment:** `CommentContext`, `localhost:1442` üzerindeki `MultiShopCommentDb` veri tabanına EF Core ile bağlanır. Migration’lar `UserComments` tablosunu ve ürün kimliği alanını tanımlar.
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
| `CommentDb` | `1442:1433` | Comment |
| `portainer` | `9000:9000`, `8000:8000` | Container yönetim arayüzü |

Redis ve MSSQL container’ları Portainer üzerinden oluşturulup yönetilir. Servislerin beklenen adresleri Redis için `localhost:6379`; Identity, Cargo, Order ve Comment SQL Server bağlantıları için sırasıyla `localhost:1433`, `localhost:1441`, `localhost:1440` ve `localhost:1442` şeklindedir. SQL Server container’larının `1433` portu host tarafında farklı portlara yayınlanır. `CommentDb`, Comment Web API’nin kendisi değil, onun kullandığı SQL Server container’ıdır; API ayrı bir ASP.NET Core projesi olarak çalıştırılır.

Uygulamaların ve veri tabanı bağımlılıklarının Docker Compose ile başlatılması henüz yapılandırılmamıştır. Yerel geliştirme ortamında Redis ve MSSQL container’ları Portainer üzerinden oluşturulup yönetilir. Container’ların çalışıyor olması tek başına veri tabanı şemalarının oluşturulduğu anlamına gelmez; servis bağlantıları ve migration ayarları da hazır olmalıdır. Catalog’un `localhost:27017` adresinde beklediği MongoDB mevcut container listesinde yer almadığı için ayrıca çalıştırılmalıdır.

## 8. Authentication ve JWT 🔐

IdentityServer, API kaynaklarını ve kapsamlarını `Config.cs` içinde tanımlar. `MultiShop.OcelotGateway`, `ResourceOcelot` audience değerini doğrular; her servis rotası ayrıca ilgili servisin izin verilen kapsamını ister. IdentityServer’da visitor, manager ve admin istemcileri için client credentials ve kullanıcı parolası akışlarına yönelik yapılandırmalar bulunur.

WebUI’de token kullanımı iki şekilde yapılır:

- `ClientCredentialTokenHandler`, `ClientCredentialTokenService` aracılığıyla ziyaretçi istemcisi adına client credentials token’ı alır, önbellekten kullanır ve API isteğine ekler. Bu token kullanıcı oturumu olmadan kullanılır; handler Catalog, Comment ve Catalog içindeki Contact servis istemcilerine eklenmiştir.
- `ResourceOwnerPasswordTokenHandler`, giriş yapmış kullanıcının oturumundaki access token’ı `IUserService`, Basket ve Discount istemcilerinin isteklerine ekler; yanıt `401 Unauthorized` olursa refresh token ile yenilemeyi dener ve isteği tekrarlar. Kullanıcı token’ı oturum açma sırasında `IdentityService` tarafından alınır.

WebUI’de typed servis istemcileri Catalog, Comment, Basket ve Discount için `Program.cs` içindeki Ocelot adresleriyle yapılandırılmıştır. Contact istemcisi Catalog rotasını kullanır. Gateway’e geçiş sürmektedir: müşteri yorum gönderimi ve bazı admin ürün detayı/görsel işlemleri doğrudan servis adreslerine gider. Discount istemcisi yapılandırmada Ocelot adresini alsa da `DiscountService` içindeki mutlak URL bu rotayı atlar. Images ve Payment için Ocelot rotaları vardır ancak WebUI typed istemcileri kaydedilmemiştir.

API erişim kuralları servise göre değişir. Catalog, Comment, Cargo, Discount ve Order controller’ları `[Authorize]`; Basket tüm controller’larda global giriş yapmış kullanıcı politikası kullanır. Ocelot rotaları ayrıca tanımlı scope’u ister. IdentityServer’daki `POST /api/Registers` local API policy gerektirir. WebUI admin controller’larının bir kısmında `[AllowAnonymous]` vardır; diğerlerinde `[Authorize]` tanımlı değildir. Visitor istemcisine tam Catalog, Comment ve Discount kapsamları verilmiştir ve WebUI bu istemciyi servis çağrılarında kullanır. Bu nedenle Admin işlemleri şu an WebUI katmanında giriş zorunluluğuyla korunmaz; bu kimlik yapılandırması üretim kullanımı için uygun değildir.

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
dotnet run --project ApiGateway/MultiShop.OcelotGateway
dotnet run --project Services/Catalog/MultiShop.Catalog
dotnet run --project Services/Comment/MultiShop.Comment
dotnet run --project Services/Discount/MultiShop.Discount
dotnet run --project Services/Order/Presentation/MultiShop.Order.WebApi
dotnet run --project Services/Cargo/MultiShop.Cargo.WebApi
dotnet run --project Services/Basket/MultiShop.Basket
dotnet run --project Frontends/MultiShop.WebUI
```

Launch profillerinde geliştirme adresleri tanımlıdır. IdentityServer `http://localhost:5001`, Ocelot Gateway `http://localhost:5000` adresindedir. Downstream API profilleri HTTP adresleri olarak Catalog `http://localhost:7070`, Discount `http://localhost:7071`, Order `http://localhost:7072`, Cargo `http://localhost:7073`, Basket `http://localhost:7074` ve Comment `http://localhost:7075` kullanır. WebUI HTTPS profili `https://localhost:7197`, HTTP profili `http://localhost:5100` adresindedir. Ocelot’un `Ocelot.json` dosyasında downstream adresleri HTTP ve bu portlarla yapılandırılmıştır; başka bir launch profili seçiliyse adres değişebilir.

Gateway rotaları servisleri başlatmaz. IdentityServer, Gateway, API’ler ve WebUI ayrı uygulamalar olarak çalıştırılmalıdır. Örnek rotalar: `http://localhost:5000/services/catalog/api/Categories` ve `http://localhost:5000/services/comment/api/Comments`.

Catalog, Discount, Order, Cargo, Basket, Comment, Payment ve Images API projelerinde Swagger yapılandırması bulunur; uygulamaya göre Development ortamında etkinleştirilir. WebUI ve API Gateway projelerinde Swagger yapılandırması yoktur.

## 10. API Endpoint Bilgileri

Özel route belirtilmedikçe controller’lar `[Route("api/[controller]")]` kullanır. CRUD istek gövdeleri ilgili action’ın kabul ettiği DTO veya command türündedir. Order ve Cargo action’larında uygun yerlerde sayısal kimlikler, Catalog’da MongoDB string kimlikleri kullanılır. Aşağıdaki endpoint’ler controller route ve HTTP özniteliklerinden çıkarılmıştır.

### Catalog — `http://localhost:7070`

| Endpoint | İşlemler |
|---|---|
| `/api/Categories` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/Products` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}`, `GET /ProductListWithCategory` ve `GET /ProductListWithCategoryByCategoryId/{id}` |
| `/api/ProductDetails` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` ve `GET /GetProductDetailByProductId/{id}` |
| `/api/ProductImages` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` ve `GET /ProductImagesByProductId/{id}` |
| `/api/Contacts` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/Brands` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/Features` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/FeatureSliders` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/OfferDiscounts` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/SpecialOffers` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |

Catalog controller’ları `[Authorize]` ile işaretlenmiştir. Ocelot üzerinden erişimde ayrıca ilgili route için tanımlı scope gerekir.

### Discount — `http://localhost:7071`

| Endpoint | İşlemler |
|---|---|
| `/api/Discounts` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/Discounts/GetCodeDetailByCodeAsync?code={code}` | `GET`: kupon koduna ait bilgileri getirir |

Controller `[Authorize]` ile korunmaktadır. WebUI kupon kodu sorgusunu çağırır; mevcut sepet toplamında kupon oranı henüz hesaba katılmaz. Sepet özetindeki KDV oranı UI kodunda sabit `%10` olarak hesaplanır.

### Order — `http://localhost:7072`

| Endpoint | İşlemler |
|---|---|
| `/api/Addresses` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/OrderDetails` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/Orderings` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |

Üç controller da kimlik doğrulama gerektirir.

### Cargo — `http://localhost:7073`

| Endpoint | İşlemler |
|---|---|
| `/api/CargoCompanies` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/CargoCustomers` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/CargoDetails` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/CargoOperations` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |

Dört controller da kimlik doğrulama gerektirir.

### Basket — `http://localhost:7074`

| Endpoint | İşlem |
|---|---|
| `/api/Baskets` | `GET`: kullanıcının sepetini getirir; `POST`: sepeti kaydeder; `DELETE`: kullanıcının sepetini siler |

Basket tüm isteklerde kimliği doğrulanmış kullanıcı ister ve kullanıcı ID’sini token claim’lerinden alır.

### Comment — `http://localhost:7075`

| Endpoint | İşlem |
|---|---|
| `/api/Comments` | `GET`: yorumları listeler; `POST`: yorum ekler; `PUT`: yorumu günceller; `DELETE?id={id}`: yorum siler |
| `/api/Comments/{id}` | `GET`: ID ile yorum getirir |
| `/api/Comments/CommentListByProductId/{productId}` | `GET`: ürüne ait yorumları listeler |

Comment API controller’ı `[Authorize]` ile korunur. Ocelot tarafındaki `/services/comment/{everything}` rotası da JWT ve `CommentFullPermission` kapsamı ister.

### Ocelot Gateway — `http://localhost:5000`

| Upstream rotası | Downstream servis | Gerekli kapsam |
|---|---|---|
| `/services/catalog/{everything}` | Catalog (`localhost:7070`) | `CatalogFullPermission` |
| `/services/comment/{everything}` | Comment (`localhost:7075`) | `CommentFullPermission` |
| `/services/discount/{everything}` | Discount (`localhost:7071`) | `DiscountFullPermission` |
| `/services/basket/{everything}` | Basket (`localhost:7074`) | `BasketFullPermission` |
| `/services/order/{everything}` | Order (`localhost:7072`) | `OrderFullPermisson` |
| `/services/cargo/{everything}` | Cargo (`localhost:7073`) | `CargoFullPermission` |
| `/services/payment/{everything}` | Payment (`localhost:7076`) | `PaymentFullPermission` |
| `/services/images/{everything}` | Images (`localhost:7077`) | `ImageFullPermission` |

Rotadaki `{everything}` bölümü downstream API’nin `/api/...` yoluna aktarılır. Örneğin `GET http://localhost:5000/services/comment/api/Comments`, Comment API’sindeki `/api/Comments` endpoint’ine yönlendirilir. Payment ve Images rotaları yapılandırılmıştır; ilgili projelerde şu an iş alanına özgü API işlemleri bulunmamaktadır.

WebUI sepet akışında giriş yapmış kullanıcının access token’ını kullanarak `GET` ve `POST /services/basket/api/Baskets` isteklerini gönderir. Sepet API’si kullanıcı kimliğini token claim’inden alır; silme endpoint’i `DELETE /services/basket/api/Baskets` şeklindedir.

### IdentityServer kullanıcı kaydı — `http://localhost:5001`

| Endpoint | İşlem |
|---|---|
| `/api/Registers` | `POST`: kullanıcı kaydı oluşturur; IdentityServer local API scope/policy gerektirir |

IdentityServer ayrıca etkileşimli kimlik doğrulama ve onay sayfaları sunar. Proje dizininde bunlar ayrı, sürümlenmiş bir REST API olarak tanımlanmamıştır. İstek alanları ve yanıt davranışları için ilgili controller/DTO dosyalarına veya her API’nin Development Swagger dokümantasyonuna bakın.
