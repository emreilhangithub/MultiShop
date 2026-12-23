# MultiShop Mikroservis Projesi 🛍️

<p align="center">
  <img src="Frontends/MultiShop.WebUI/wwwroot/images/linkedin/01-multishop-linkedin-kapak.png" width="100%" alt="MultiShop mikroservis tabanlı e-ticaret projesi kapak görseli">
</p>

MultiShop, .NET 6 üzerinde çalışan mikroservis tabanlı bir e-ticaret projesidir. ASP.NET Core MVC müşteri arayüzü, IdentityServer4 kimlik sunucusu ve Ocelot API Gateway’in yanında Catalog, Basket, Discount, Order, Cargo, Comment ve Message API’lerini içerir. Çözümde ayrıca SignalR tabanlı gerçek zamanlı yorum sayacı, RabbitMQ deneme API’si ve RapidAPI için başlangıç MVC projesi bulunur.

## 1. Proje Hakkında

Çözüm, e-ticaret işlevlerini ayrı ASP.NET Core projelerine böler. Catalog verileri MongoDB’de; Basket sepet kayıtları Redis’te; IdentityServer, Order, Cargo, Discount ve Comment verileri SQL Server’da; kullanıcı mesajları PostgreSQL’de tutulur. `MultiShop.OcelotGateway`, yapılandırılmış API isteklerini ilgili servislere yönlendirir. WebUI’de Catalog, Basket, Comment, Contact, Discount ve Message için servis istemcileri vardır. Bazı işlemler hâlâ doğrudan servis adreslerine gider. Admin panelindeki katalog, kullanıcı, yorum, kupon ve mesaj sayaçları servislerden alınır; bazı dashboard kartları ise örnek/sabit değerler gösterir.

### Proje Görselleri 🖼️

`MultiShop.WebUI` ekran görüntüleri üç kullanıcı deneyimini gösterir: giriş yapmadan gezinen ziyaretçi, giriş yapmış müşteri ve admin paneli. Ziyaretçi tarafındaki katalog ve ürün bilgileri Catalog API’den dinamik alınır. Giriş yapan kullanıcı hesabına ait sipariş ve mesaj ekranlarına erişir; sepeti Basket API üzerinden okunur ve Redis’te kullanıcı kimliğiyle saklanır. Admin ekranlarında katalog yönetimi, yorumlar, kullanıcılar ve istatistikler yer alır.

```text
Müşteri arayüzü
├── Mağaza: ana sayfa, ürün listesi ve ürün detayları
├── Alışveriş: sepet, indirim kuponu ve ödeme adımı
├── Hesap: kayıt, giriş, profil ve sipariş/kargo takibi
└── Yönetim: katalog, kampanya, yorum ve kullanıcı işlemleri
```

<details open>
<summary>🛍️ Ziyaretçi Arayüzü</summary>

| **Ana Sayfa** | **Ürün Listesi** |
|---|---|
| <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/DefaultUI/Home.png" width="480" alt="MultiShop ana sayfası"> | <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/DefaultUI/ProductList.png" width="480" alt="Ürün listesi ve filtreler"> |

| **Ürün Detayı** | **Sepet** |
|---|---|
| <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/DefaultUI/ProductDetail.png" width="480" alt="Ürün detay sayfası"> | <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/DefaultUI/ShoppingCart.png" width="480" alt="Alışveriş sepeti ve sipariş özeti"> |

| **Yorumlar** | **Ödeme** |
|---|---|
| <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/DefaultUI/Comment.png" width="480" alt="Ürün yorumları"> | <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/DefaultUI/Payment.png" width="480" alt="Ödeme ekranı"> |

<p align="center"><strong>Sipariş</strong><br><img src="Frontends/MultiShop.WebUI/wwwroot/images/project/DefaultUI/Order.png" width="720" alt="Sipariş ekranı"></p>

<p align="center"><strong>İletişim</strong><br><img src="Frontends/MultiShop.WebUI/wwwroot/images/project/DefaultUI/Contact.png" width="720" alt="İletişim formu ve harita"></p>

</details>

<details open>
<summary>👤 Giriş Yapan Kullanıcı</summary>

| **Giriş** | **Kayıt** |
|---|---|
| <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/UserUI/login.png" width="480" alt="Kullanıcı girişi"> | <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/UserUI/register.png" width="480" alt="Yeni kullanıcı kaydı"> |

| **Gelen Kutusu** | **Gönderilen Mesajlar** |
|---|---|
| <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/UserUI/inbox.png" width="480" alt="Kullanıcı gelen kutusu"> | <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/UserUI/sendbox.png" width="480" alt="Kullanıcı gönderilen mesajları"> |

<p align="center"><strong>Siparişlerim</strong><br><img src="Frontends/MultiShop.WebUI/wwwroot/images/project/UserUI/myorder.png" width="720" alt="Kullanıcının siparişleri"></p>

</details>

<details open>
<summary>🛠️ Admin Paneli</summary>

| **Kategoriler** | **Ürünler** |
|---|---|
| <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/AdminUI/category.png" width="480" alt="Admin kategori yönetimi"> | <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/AdminUI/product.png" width="480" alt="Admin ürün yönetimi"> |

| **Markalar** | **Slider Görselleri** |
|---|---|
| <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/AdminUI/Brand.png" width="480" alt="Admin marka yönetimi"> | <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/AdminUI/sliderfeature.png" width="480" alt="Admin slider ve öne çıkan görsel yönetimi"> |

| **Öne Çıkan Alanlar** | **Özel Teklifler** |
|---|---|
| <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/AdminUI/onecikanlar.png" width="480" alt="Admin öne çıkan alan yönetimi"> | <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/AdminUI/SpecialOffer.png" width="480" alt="Admin özel teklif yönetimi"> |

| **İndirim Teklifleri** | **Yorumlar** |
|---|---|
| <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/AdminUI/OfferDiscount.png" width="480" alt="Admin indirim teklifleri"> | <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/AdminUI/comment.png" width="480" alt="Admin yorum yönetimi"> |

| **Kullanıcılar** | **İstatistikler** |
|---|---|
| <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/AdminUI/userlist.png" width="480" alt="Admin kullanıcı listesi"> | <img src="Frontends/MultiShop.WebUI/wwwroot/images/project/AdminUI/Statistic.png" width="480" alt="Admin paneli istatistikleri"> |

<p align="center"><strong>Hakkında</strong><br><img src="Frontends/MultiShop.WebUI/wwwroot/images/project/AdminUI/about.png" width="720" alt="Admin hakkında ekranı"></p>

</details>

## 2. Kullanılan Teknolojiler

### Dil ve Platform

- **C#** — Servis ve uygulamaların geliştirildiği programlama dili.
- **.NET 6** — Çözümdeki projelerin hedef çalışma platformu.

### Web Uygulamaları

- **ASP.NET Core Web API** — Catalog, Basket, Discount, Order, Cargo, Comment ve Message servisleri. Payment ve Images projeleri çözümde bulunur; mevcut içerikleri temel şablon seviyesindedir.
- **ASP.NET Core MVC** — Müşteri arayüzü ve admin sayfaları.
- **Ocelot API Gateway** — API isteklerini servis bazlı rotalara yönlendirir; rotalarda JWT ve kapsam doğrulaması yapılandırılmıştır.

### Kimlik Doğrulama

- **IdentityServer4 / ASP.NET Core Identity** — Kimlik doğrulama, kullanıcı yönetimi ve token üretimi.
- **JWT Bearer Authentication** — API isteklerinde access token doğrulama.

### Veri Tabanları ve Veri Erişimi

- **Microsoft SQL Server (MSSQL)** — IdentityServer, Cargo, Discount, Order ve Comment servislerinin ilişkisel veri tabanı.
- **PostgreSQL** — Message servisinin `MultiShopMessageDb` veri tabanı.
- **Entity Framework Core** — IdentityServer, Cargo, Order ve Comment servislerinde SQL Server veri erişimi. Discount projesinde EF Core context’i ve migration dosyaları da bulunur.
- **Dapper** — Discount servisinin kupon CRUD işlemlerinde SQL sorgularını MSSQL veri tabanında çalıştırır.
- **MongoDB** — Catalog servisi, `MultiShopCatalogDb` veri tabanında kategori, ürün, ürün detayı, ürün görseli, marka, özellik, slider ve teklif verilerini ayrı koleksiyonlarda saklar.
- **Redis** — Basket servisi, kullanıcı sepetini `UserId` anahtarıyla JSON olarak saklar; sepeti okuma, güncelleme ve silme işlemlerinde Redis’i kullanır.

### Mesajlaşma ve Gerçek Zamanlı İletişim

- **RabbitMQ** — Ayrı RabbitMQMessage API projesinde kuyruk mesajı yayımlama/tüketme denemesi bulunur; proje şu an e-ticaret servis akışına veya Ocelot’a bağlanmamıştır.
- **SignalR** — Admin test ekranında yorum sayısını hub üzerinden istemciye anlık iletmek için kullanılır.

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

```mermaid
flowchart TB
    Browser[Tarayıcı] --> UI[MultiShop.WebUI<br/>ASP.NET Core MVC]
    UI -->|API çağrıları| GW[MultiShop.OcelotGateway<br/>localhost:5000]
    Auth[IdentityServer<br/>localhost:5001] -.->|JWT access token| UI
    Auth -.->|Token doğrulama / scope| GW
    GW --> Catalog[Catalog API]
    GW --> Basket[Basket API]
    GW --> Discount[Discount API]
    GW --> Order[Order API]
    GW --> Cargo[Cargo API]
    GW --> Comment[Comment API]
    GW --> Message[Message API]
    Catalog --> Mongo[(MongoDB)]
    Basket --> Redis[(Redis 🟥)]
    Auth --> SQL1[(MSSQL 🐳)]
    Discount --> SQL2[(MSSQL 🐳)]
    Order --> SQL3[(MSSQL 🐳)]
    Cargo --> SQL4[(MSSQL 🐳)]
    Comment --> SQL5[(MSSQL 🐳)]
    Message --> Pg[(PostgreSQL)]
    UI -->|Admin test ekranı| Hub[SignalR Hub<br/>/signalrhub]
    Hub -->|Yorum sayısı| Comment
    RabbitApi[RabbitMQMessage API<br/>bağımsız deneme] --> Rabbit[(RabbitMQ broker)]
    Rapid[RAPID API MVC başlangıç projesi]
```

Şema, çözümdeki uygulama ve veri ilişkilerini gösterir. Ocelot yalnızca kendisine tanımlı istekleri yönlendirir; servisleri başlatmaz. RabbitMQMessage ve SignalR projeleri mevcut Ocelot rotalarına dahil değildir. MongoDB, PostgreSQL ve RabbitMQ için proje kökünde ortak Docker Compose yapılandırması bulunmadığından, bu bağımlılıkların ayrıca sağlanması gerekir.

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
                   │                              ├── Comment, Discount ve Message
                   │                              └── Bazı işlemler doğrudan API adresine gider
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
       ├── /services/images/*   → Images
       └── /services/message/*  → Message

API servisleri (servis ve route yapılandırmasına göre yetki denetimi)
  ├── Catalog  ── MongoDB
  ├── Basket   ── Redis (Docker)
  ├── Discount ── SQL Server
  ├── Order    ── SQL Server / EF Core (Docker)
  ├── Cargo    ── SQL Server / EF Core (Docker)
  ├── Comment  ── SQL Server / EF Core (Docker)
  └── Message  ── PostgreSQL

Bağımsız yardımcı uygulamalar
  ├── SignalRRealTimeApi ── /signalrhub (admin test ekranındaki yorum sayacı)
  ├── RabbitMQMessageApi ── RabbitMQ (bağımsız kuyruk denemesi)
  └── RapidApiWebUI ── RapidAPI için başlangıç MVC projesi
```

Ocelot servisleri başlatmaz; API Gateway ve arka uç servisleri ayrı uygulamalar olarak çalıştırılır. Gateway’in taban adresi `http://localhost:5000`, IdentityServer adresi `http://localhost:5001` şeklindedir. Ocelot rotaları `ApiGateway/MultiShop.OcelotGateway/Ocelot.json` içinde tanımlanır. Gateway rotaları JWT Bearer doğrulaması ve servise göre izin verilen kapsamları kullanır. WebUI’de Catalog, Basket, Comment, Discount ve Message için Ocelot tabanlı typed istemciler tanımlanmıştır. Bazı controller işlemleri doğrudan servis adresi kullanır; Discount istemcisinin çağrı kodu mutlak `localhost:7071` adresine gittiğinden Gateway rotasını kullanmaz. SignalR test ekranı `https://localhost:7266` adresindeki hub’a doğrudan bağlanır.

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
    ├── Message/MultiShop.Message/            # PostgreSQL kullanan kullanıcı mesaj API'si
    ├── Payment/MultiShop.Payment/           # Temel ASP.NET Core şablon projesi
    ├── RabbitMQMessage/MultiShop.RabbitMQMessageApi/ # Bağımsız RabbitMQ kuyruk denemesi
    ├── RapidApi/MultiShop.RapidApiWebUI/     # RapidAPI için başlangıç MVC projesi
    ├── SignalRRealTime/MultiShop.SignalRRealTimeApi/ # SignalR yorum sayacı hub'ı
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
| `MultiShop.WebUI` | ASP.NET Core MVC müşteri ve admin arayüzü; dinamik katalog, ürün detayları/görselleri, yorumlar, iletişim, sepet, mesajlaşma ve istatistik ekranları. | Catalog, Basket, Comment, Discount ve Message için Ocelot tabanlı servis istemcileri vardır; bazı UI çağrıları doğrudan API adresine gider. |
| `MultiShop.IdentityServer` | Kullanıcı kimliği, giriş/onay arayüzü, token üretimi, istemci/API kaynak yapılandırması ve kullanıcı kayıt endpoint’i. | ASP.NET Core Identity ve SQL Server yapılandırması. |
| `MultiShop.Catalog` | Kategoriler, ürünler, ürün detayları/görselleri, markalar, özellikler, slider ve teklif verileri. | MongoDB koleksiyonları. |
| `MultiShop.Basket` | Giriş yapmış kullanıcının sepetini kullanıcı kimliğine göre okuma ve kaydetme; UI ürün ekleme/çıkarma akışı. | Redis. |
| `MultiShop.Discount` | Kupon CRUD işlemleri ve koda göre kupon bilgisi sorgulama. | SQL Server bağlantı yapılandırması; servis `DapperContext` kullanır. |
| `MultiShop.Order.WebApi` | Adresler, sipariş detayları ve siparişler; CQRS/MediatR işleyicileri Application projesindedir. | EF Core / SQL Server. |
| `MultiShop.Cargo.WebApi` | Kargo şirketleri, müşterileri, detayları ve operasyonları. | EF Core / SQL Server kullanan Cargo veri katmanı. |
| `MultiShop.Comment` | Ürün yorumlarını listeleme, ürüne göre sorgulama, ekleme, güncelleme ve silme. | EF Core / SQL Server; `CommentDb` container’ı için yerel bağlantı `localhost:1442`. |
| `MultiShop.Message` | Kullanıcı mesajları, gelen/giden kutuları ve mesaj sayaçları. | EF Core / PostgreSQL; yerel ayar `localhost:5432`, `MultiShopMessageDb`. |
| `MultiShop.OcelotGateway` | Servis API isteklerini Ocelot rotalarına göre yönlendirir ve JWT/kapsam denetimi uygular. | Servis rotaları `Ocelot.json`, IdentityServer adresi `appsettings.json` içinde yapılandırılmıştır. |
| `MultiShop.Payment`, `MultiShop.Images` | Çözümde bulunan temel ASP.NET Core projeleri. | Şu an iş alanına özgü endpoint veya servis işlemleri uygulanmış görünmüyor. |
| `MultiShop.SignalRRealTimeApi` | SignalR hub üzerinden admin test sayfasına toplam yorum sayısını iletir. | Doğrudan `https://localhost:7266/signalrhub`; Ocelot rotası yoktur. |
| `MultiShop.RabbitMQMessageApi` | RabbitMQ’ya mesaj gönderme ve kuyruktan alma denemesi. | RabbitMQ broker’ı `localhost` üzerinde beklenir; şu an Ocelot ve mağaza akışına bağlı değildir. POST ve GET farklı kuyruk adları kullandığından birlikte mesaj alışverişi yapmaz. |
| `MultiShop.RapidApiWebUI` | RapidAPI entegrasyonu için eklenmiş başlangıç MVC projesi. | API tüketim akışı henüz uygulanmamıştır. |

## 6. Veritabanı ve Redis Kullanımı

### MongoDB 🍃

Catalog servisleri `Services/Catalog/MultiShop.Catalog/appsettings.json` içindeki `DatabaseSettings` bölümünü kullanarak `MongoClient` oluşturur. Veri tabanı adı `MultiShopCatalogDb`; koleksiyonlar `Categories`, `Products`, `ProductDetails`, `ProductImages`, `Brands`, `Features`, `FeatureSliders`, `OfferDiscounts` ve `SpecialOffers` olarak yapılandırılmıştır. Yerel bağlantı adresi `mongodb://localhost:27017` şeklindedir.

### Redis 🟥

Basket, appsettings dosyasındaki `RedisSettings:Host` ve `RedisSettings:Port` değerlerini okur. Varsayılan değerler `localhost` ve `6379`’dur. `RedisService`, StackExchange.Redis kullanır; sepet kayıtları kullanıcı kimliğine göre tutulur.

### PostgreSQL 🐘

Message servisi `appsettings.json` içindeki PostgreSQL bağlantı dizesiyle `MultiShopMessageDb` veri tabanına bağlanır (`localhost:5432`). Mesaj entity’leri EF Core ve Npgsql sağlayıcısı üzerinden saklanır. Projede bu veritabanı için Docker container tanımı bulunmadığından PostgreSQL ayrıca kurulup çalıştırılmalıdır.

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
| PostgreSQL | `localhost:5432` (Message ayarı; container eşlemesi proje içinde tanımlı değil) | Message |
| RabbitMQ broker | İstemci `localhost` varsayılan adresini kullanır; container eşlemesi proje içinde tanımlı değil | RabbitMQMessage API denemesi |
| `portainer` | `9000:9000`, `8000:8000` | Container yönetim arayüzü |

Redis ve MSSQL container’ları Portainer üzerinden oluşturulup yönetilir. Servislerin beklenen adresleri Redis için `localhost:6379`; Identity, Cargo, Order ve Comment SQL Server bağlantıları için sırasıyla `localhost:1433`, `localhost:1441`, `localhost:1440` ve `localhost:1442` şeklindedir. SQL Server container’larının `1433` portu host tarafında farklı portlara yayınlanır. `CommentDb`, Comment Web API’nin kendisi değil, onun kullandığı SQL Server container’ıdır; API ayrı bir ASP.NET Core projesi olarak çalıştırılır.

Uygulamaların ve veri tabanı bağımlılıklarının Docker Compose ile başlatılması henüz yapılandırılmamıştır. Yerel geliştirme ortamında Redis ve MSSQL container’ları Portainer üzerinden oluşturulup yönetilir. Container’ların çalışıyor olması tek başına veri tabanı şemalarının oluşturulduğu anlamına gelmez; servis bağlantıları ve migration ayarları da hazır olmalıdır. Catalog’un `localhost:27017` adresinde beklediği MongoDB, Message’ın PostgreSQL’i ve RabbitMQ broker’ı ayrıca sağlanmalıdır.

## 8. Authentication ve JWT 🔐

IdentityServer, API kaynaklarını ve kapsamlarını `Config.cs` içinde tanımlar. `MultiShop.OcelotGateway`, `ResourceOcelot` audience değerini doğrular; her servis rotası ayrıca ilgili servisin izin verilen kapsamını ister. IdentityServer’da visitor, manager ve admin istemcileri için client credentials ve kullanıcı parolası akışlarına yönelik yapılandırmalar bulunur.

WebUI’de token kullanımı iki şekilde yapılır:

- `ClientCredentialTokenHandler`, `ClientCredentialTokenService` aracılığıyla ziyaretçi istemcisi adına client credentials token’ı alır, önbellekten kullanır ve API isteğine ekler. Bu token kullanıcı oturumu olmadan kullanılır; handler Catalog, Comment ve Catalog içindeki Contact servis istemcilerine eklenmiştir.
- `ResourceOwnerPasswordTokenHandler`, giriş yapmış kullanıcının oturumundaki access token’ı `IUserService`, Basket ve Discount istemcilerinin isteklerine ekler; yanıt `401 Unauthorized` olursa refresh token ile yenilemeyi dener ve isteği tekrarlar. Kullanıcı token’ı oturum açma sırasında `IdentityService` tarafından alınır.

WebUI’de typed servis istemcileri Catalog, Comment, Basket ve Discount için `Program.cs` içindeki Ocelot adresleriyle yapılandırılmıştır. Contact istemcisi Catalog rotasını kullanır. Gateway’e geçiş sürmektedir: müşteri yorum gönderimi ve bazı admin ürün detayı/görsel işlemleri doğrudan servis adreslerine gider. Discount istemcisi yapılandırmada Ocelot adresini alsa da `DiscountService` içindeki mutlak URL bu rotayı atlar. Images ve Payment için Ocelot rotaları vardır ancak WebUI typed istemcileri kaydedilmemiştir.

API erişim kuralları servise göre değişir. Catalog, Comment, Cargo, Discount, Order ve Message controller’ları `[Authorize]`; Basket tüm controller’larda global giriş yapmış kullanıcı politikası kullanır. Ocelot rotaları ayrıca tanımlı scope’u ister. IdentityServer’daki `POST /api/Registers` local API policy gerektirir. SignalR hub ve RabbitMQMessage API’de JWT doğrulaması yapılandırılmamıştır. WebUI admin controller’larının bir kısmında `[AllowAnonymous]` vardır; diğerlerinde `[Authorize]` tanımlı değildir. Visitor istemcisine tam Catalog, Comment ve Discount kapsamları verilmiştir ve WebUI bu istemciyi servis çağrılarında kullanır. Bu nedenle Admin işlemleri şu an WebUI katmanında giriş zorunluluğuyla korunmaz; bu kimlik yapılandırması üretim kullanımı için uygun değildir.

## 9. Projenin Kurulum ve Çalıştırma Adımları

### Gereksinimler

- .NET 6 SDK
- Visual Studio 2022 veya .NET destekleyen başka bir geliştirme ortamı (isteğe bağlı)
- Catalog için MongoDB, Basket için Redis, ilişkisel servisler için SQL Server ve Message için PostgreSQL
- RabbitMQ broker’ı yalnızca RabbitMQMessage API denemesini çalıştırmak için gereklidir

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
dotnet run --project Services/Message/MultiShop.Message
dotnet run --project Services/Discount/MultiShop.Discount
dotnet run --project Services/Order/Presentation/MultiShop.Order.WebApi
dotnet run --project Services/Cargo/MultiShop.Cargo.WebApi
dotnet run --project Services/Basket/MultiShop.Basket
dotnet run --project Services/SignalRRealTime/MultiShop.SignalRRealTimeApi
dotnet run --project Services/RabbitMQMessage/MultiShop.RabbitMQMessageApi
dotnet run --project Services/RapidApi/MultiShop.RapidApiWebUI
dotnet run --project Frontends/MultiShop.WebUI
```

Launch profillerinde geliştirme adresleri tanımlıdır. IdentityServer `http://localhost:5001`, Ocelot Gateway `http://localhost:5000` adresindedir. Downstream API profilleri HTTP adresleri olarak Catalog `http://localhost:7070`, Discount `http://localhost:7071`, Order `http://localhost:7072`, Cargo `http://localhost:7073`, Basket `http://localhost:7074`, Comment `http://localhost:7075` ve Message `http://localhost:7078` kullanır. SignalR API `https://localhost:7266` / `http://localhost:5254`, RabbitMQMessage API `https://localhost:7039` / `http://localhost:5291`, RapidApiWebUI `https://localhost:7276` / `http://localhost:5155` adreslerindedir. WebUI HTTPS profili `https://localhost:7197`, HTTP profili `http://localhost:5100` adresindedir. Ocelot’un `Ocelot.json` dosyasında downstream adresleri HTTP ve bu portlarla yapılandırılmıştır; başka bir launch profili seçiliyse adres değişebilir.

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

| İstatistik endpoint’i | İşlem |
|---|---|
| `/api/Statistics/GetBrandCount` | `GET`: marka sayısı |
| `/api/Statistics/GetCategoryCount` | `GET`: kategori sayısı |
| `/api/Statistics/GetProductCount` | `GET`: ürün sayısı |
| `/api/Statistics/GetProductAvgPrice` | `GET`: ortalama ürün fiyatı |
| `/api/Statistics/GetMaxPriceProductName` | `GET`: en yüksek fiyatlı ürün adı |
| `/api/Statistics/GetMinPriceProductName` | `GET`: en düşük fiyatlı ürün adı |

### Discount — `http://localhost:7071`

| Endpoint | İşlemler |
|---|---|
| `/api/Discounts` | `GET`, `POST`, `PUT`, `DELETE`; ayrıca `GET /{id}` |
| `/api/Discounts/GetCodeDetailByCodeAsync?code={code}` | `GET`: kupon koduna ait bilgileri getirir |
| `/api/Discounts/GetDiscountCouponCount` | `GET`: tanımlı kupon sayısı |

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
| `/api/Comments/GetActiveCommentCount` | `GET`: aktif yorum sayısı |
| `/api/Comments/GetPassiveCommentCount` | `GET`: pasif yorum sayısı |
| `/api/CommentStatistics` | `GET`: toplam yorum sayısı; anonim erişime açıktır |

Comment API controller’ı `[Authorize]` ile korunur. Ocelot tarafındaki `/services/comment/{everything}` rotası da JWT ve `CommentFullPermission` kapsamı ister.

### Message — `http://localhost:7078`

| Endpoint | İşlemler |
|---|---|
| `/api/UserMessage` | `GET`, `POST`, `PUT`, `DELETE`: kullanıcı mesajlarını listeleme ve yönetme |
| `/api/UserMessage/GetMessageSendbox?id={userId}` | `GET`: gönderilen mesajlar |
| `/api/UserMessage/GetMessageInbox?id={userId}` | `GET`: gelen mesajlar |
| `/api/UserMessage/GetTotalMessageCount` | `GET`: toplam mesaj sayısı |
| `/api/UserMessage/GetTotalMessageCountByReceiverId?id={userId}` | `GET`: alıcıya ait mesaj sayısı |
| `/api/UserMessageStatistics` | `GET`: genel mesaj sayısı; anonim erişime açıktır |

Mesaj CRUD controller’ı JWT doğrulaması ister. Ocelot rotası `/services/message/{everything}` üzerinden tanımlanmıştır.

### SignalR gerçek zamanlı API — `https://localhost:7266`

| Hub adresi | İşlemler |
|---|---|
| `/signalrhub` | `SendStatisticCount` çağrısı toplam yorum sayısını `ReceiveCommentCount` olayıyla istemcilere yollar |

Admin `Test/Index` sayfası bu hub’ı doğrudan kullanır. SignalR endpoint’i için Ocelot rotası tanımlı değildir.

### RabbitMQMessage API — `http://localhost:5291` / `https://localhost:7039`

| Endpoint | İşlemler |
|---|---|
| `/api/Message` | `POST`: `Kuyruk2` kuyruğuna örnek mesaj gönderir; `GET`: `Kuyruk1` kuyruğundan mesaj okumayı dener |

Bu proje kuyruk kullanımına yönelik bağımsız bir denemedir. POST ve GET farklı kuyruk adlarını kullandığından, mevcut haliyle POST ile gönderilen mesaj GET tarafından okunmaz. API için Ocelot rotası tanımlı değildir.

### RapidApiWebUI — `https://localhost:7276` / `http://localhost:5155`

Bu proje çözümde başlangıç MVC uygulaması olarak bulunur; RapidAPI tüketen bir iş akışı henüz uygulanmamıştır.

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
| `/services/message/{everything}` | Message (`localhost:7078`) | `MessageFullPermission` |

Rotadaki `{everything}` bölümü downstream API’nin `/api/...` yoluna aktarılır. Örneğin `GET http://localhost:5000/services/comment/api/Comments`, Comment API’sindeki `/api/Comments` endpoint’ine yönlendirilir. Payment ve Images rotaları yapılandırılmıştır; ilgili projelerde şu an iş alanına özgü API işlemleri bulunmamaktadır.

WebUI sepet akışında giriş yapmış kullanıcının access token’ını kullanarak `GET` ve `POST /services/basket/api/Baskets` isteklerini gönderir. Sepet API’si kullanıcı kimliğini token claim’inden alır; silme endpoint’i `DELETE /services/basket/api/Baskets` şeklindedir.

### IdentityServer kullanıcı kaydı — `http://localhost:5001`

| Endpoint | İşlem |
|---|---|
| `/api/Registers` | `POST`: kullanıcı kaydı oluşturur; IdentityServer local API scope/policy gerektirir |
| `/api/Statistics` | `GET`: kayıtlı kullanıcı sayısını döndürür; local API policy gerektirir |

IdentityServer ayrıca etkileşimli kimlik doğrulama ve onay sayfaları sunar. Proje dizininde bunlar ayrı, sürümlenmiş bir REST API olarak tanımlanmamıştır. İstek alanları ve yanıt davranışları için ilgili controller/DTO dosyalarına veya her API’nin Development Swagger dokümantasyonuna bakın.
