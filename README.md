# NetStarter - .NET 10 Microservice Boilerplate 🚀

NetStarter, modern web geliştirmede kullanılan endüstri standardı pattern'leri ve teknolojileri içeren, **.NET 10** tabanlı, tamamen modüler ve **Production-Ready (Canlıya Hazır)** bir Microservice Başlangıç Kitidir.

Bu proje, dağıtık sistemler geliştirirken ihtiyaç duyulan **Authentication**, **Asenkron İletişim**, **Loglama**, **Caching**, **Rate Limiting** ve **Gerçek Zamanlı Bildirim** gibi temel yapı taşlarını hazır olarak sunar.

## 🌟 Özellikler

- **Microservice Mimarisi**: Birbirinden bağımsız çalışan Identity, Product, Order ve Notification servisleri.
- **API Gateway (Ocelot)**: Tüm servisler için tek bir giriş noktası ve yönlendirme.
- **Asenkron İletişim**: **MassTransit** ve **RabbitMQ** ile Event-Driven mimari.
- **Gerçek Zamanlı Bildirimler**: **SignalR** ile anlık kullanıcı ve grup bildirimleri.
- **Veri Erişimi**: **EF Core** (Code First), **Repository** ve **Unit of Work** desenleri (SQL Server).
- **Güçlü Arama**: **Elasticsearch** entegrasyonu ile yüksek performanslı ürün arama.
- **Caching & Feature Flags**: **Redis** tabanlı dağıtık cache ve dinamik özellik yönetimi.
- **Loglama**: **Serilog** ile yapılandırılmış loglama ve **Elasticsearch** + **Kibana** ile görselleştirme.
- **Güvenlik**: **JWT** (JSON Web Token) tabanlı Authentication ve Authorization.
- **Resiliency**: **Rate Limiting** (Fixed, Sliding, Token Bucket, Concurrency) ile servis koruması.

## 🏗 Mimari Yapı

Proje, her microservis içinde **Clean Architecture (Temiz Mimari)** prensiplerini uygular:

- **Domain**: Varlıklar (Entities) ve iş kuralları (Bağımlılık yok).
- **Application**: İş mantığı, DTO'lar, Arayüzler (Domain'e bağımlı).
- **Infrastructure**: Veritabanı, dış servis entegrasyonları (Application'a bağımlı).
- **API**: REST Controller'lar ve sunum katmanı (Application ve Infrastructure'a bağımlı).

### 🏗 Genel Mimari Şeması

```mermaid
graph TD
    Client["📱 Client / SPA / Mobile"] --> Gateway["🌐 API Gateway (Ocelot)"]

    subgraph Gateway_Layer [Gateway & Resiliency]
        Gateway --> RateLimit["🛡️ Rate Limiting Middleware"]
    end

    subgraph Microservices [Microservices]
        Order["📦 Order Service
        (CRUD + Events)"]
        Product["🛒 Product Service
        (CRUD + Search)"]
        Identity["🔐 Identity Service
        (JWT + Features)"]
        Notification["🔔 Notification Service
        (SignalR)"]
    end

    Gateway --> Order
    Gateway --> Product
    Gateway --> Identity
    Gateway --> Notification

    subgraph Event_Bus [Message Broker]
        Bus["🚌 MassTransit / RabbitMQ"]
    end

    Order -->|"Publish: OrderCreated"| Bus
    Bus -->|"Consume"| Notification

    subgraph Infrastructure_Layer [Infrastructure & Storage]
        Elastic["🔍 Elasticsearch
        (Logging / Search)"]
        SQL["🗄️ SQL Server
        (Data Persistence)"]
        Redis["⚡ Redis
        (Cache / Feature Flags)"]
    end

    Order --> SQL
    Product --> SQL
    Product --> Elastic
    Identity --> Redis

    Order -.->|"Logs"| Elastic
    Product -.->|"Logs"| Elastic
    Identity -.->|"Logs"| Elastic
    Notification -.->|"Logs"| Elastic

    Elastic --> Kibana["📊 Kibana"]
```

### Servisler

1.  **Identity Service**: Kullanıcı kaydı, giriş, token üretimi ve doğrulama.
2.  **Product Service**: Ürün yönetimi (CRUD) ve Elasticsearch arama.
3.  **Order Service**: Sipariş oluşturma ve yönetimi.
4.  **Notification Service**: Sistem olaylarını dinler ve kullanıcılara anlık bildirim gönderir.
5.  **Gateway**: Ocelot Reverse Proxy.

## 🛠 Teknoloji Yığını

| Kategori             | Teknoloji                                                       |
| :------------------- | :-------------------------------------------------------------- |
| **Framework**        | .NET 10 (ASP.NET Core)                                          |
| **Veritabanı**       | MSSQL Server (Ana DB), Elasticsearch (Arama/Log), Redis (Cache) |
| **Message Broker**   | RabbitMQ (MassTransit)                                          |
| **API Gateway**      | Ocelot                                                          |
| **Containerization** | Docker & Docker Compose                                         |
| **Build/CI/CD**      | GitHub Actions                                                  |

## 🚀 Kurulum ve Çalıştırma

Projeyi çalıştırmak için bilgisayarınızda **Docker Desktop** yüklü olması yeterlidir.

### 1. Docker ile Başlatma (Önerilen)

Tüm altyapıyı (SQL, RabbitMQ, Redis, Elastic) ve servisleri tek komutla ayağa kaldırın:

```bash
cd docker
docker-compose up -d --build
```

Bu işlem ilk seferde imajların indirilmesi nedeniyle birkaç dakika sürebilir.

### 2. Erişim Bilgileri

Sistem ayağa kalktıktan sonra aşağıdaki adreslerden erişebilirsiniz:

| Servis               | URL (Localhost)          | Port  | Açıklama                                                  |
| :------------------- | :----------------------- | :---- | :-------------------------------------------------------- |
| **API Gateway**      | `http://localhost:5000`  | 5000  | Ana giriş kapısı. Tüm istekler buraya yapılmalı.          |
| **Identity API**     | `http://localhost:5001`  | 5001  | Kullanıcı işlemleri (Swagger: `/swagger`)                 |
| **Product API**      | `http://localhost:5002`  | 5002  | Ürün işlemleri (Swagger: `/swagger`)                      |
| **Order API**        | `http://localhost:5003`  | 5003  | Sipariş işlemleri (Swagger: `/swagger`)                   |
| **Notification API** | `http://localhost:5004`  | 5004  | Bildirim servisi (Swagger: `/swagger`)                    |
| **Kibana**           | `http://localhost:5601`  | 5601  | Logları izlemek için arayüz.                              |
| **RabbitMQ**         | `http://localhost:15672` | 15672 | Mesaj kuyruklarını izlemek için (User/Pass: guest/guest). |

### 3. Nasıl Test Edilir?

1.  **Kullanıcı Oluştur**:
    - `POST http://localhost:5000/api/auth/register` adresine istek atın.
2.  **Giriş Yap ve Token Al**:
    - `POST http://localhost:5000/api/auth/login` ile JWT Token alın.
3.  **Authorized İstek Yap**:
    - Aldığınız token'ı Header'a ekleyin: `Authorization: Bearer <TOKEN>`
    - `POST http://localhost:5000/api/orders` ile sipariş oluşturun.
4.  **Bildirimleri İzle**:
    - `ws://localhost:5000/notifications-hub?access_token=<TOKEN>` adresine WebSocket ile bağlanın.
    - Sipariş oluşturduğunuzda anlık bildirim düştüğünü göreceksiniz.

## 🧪 Testler

Unit ve Integration testlerini çalıştırmak için proje ana dizininde:

```bash
dotnet test
```

## 📦 CI/CD Pipeline

Proje, GitHub Actions kullanılarak otomatik derleme ve Docker Hub'a deploy süreçlerini içerir (`.github/workflows/ci-cd.yml`).
Her `push` işleminde kod derlenir ve testler çalıştırılır. `main` branch'e yapılan merge işlemlerinde Docker imajları oluşturulur.
