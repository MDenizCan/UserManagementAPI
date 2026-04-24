# Datasoft Sunum Projesi - Kullanıcı Yönetim Sistemi

Bu proje, .NET 10 kullanılarak geliştirilmiş, temel kullanıcı yönetim işlemlerini (CRUD) ve kimlik doğrulama süreçlerini (Kayıt Olma, Giriş Yapma) kapsayan bir Web API uygulamasıdır.

## 🚀 Kullanılan Teknolojiler

Projede modern ve performanslı bir yapı oluşturmak adına aşağıdaki teknolojiler tercih edilmiştir:

- **Backend Framework:** [.NET 10](https://dotnet.microsoft.com/) - En güncel .NET sürümü ile yüksek performans ve güvenlik.
- **Web API:** [ASP.NET Core Web API](https://learn.microsoft.com/en-us/aspnet/core/web-api/) - RESTful servis mimarisi.
- **Veritabanı (DBMS):** [SQLite](https://www.sqlite.org/) - Hafif, dosya tabanlı ve kolay yönetilebilir ilişkisel veritabanı.
- **ORM (Object-Relational Mapping):** [Entity Framework Core 10](https://learn.microsoft.com/en-us/ef/core/) - Veritabanı işlemleri için modern ORM katmanı.
- **Güvenlik:** [BCrypt.Net-Next](https://github.com/BcryptNet/bcrypt.net) - Parolaların güvenli bir şekilde hash'lenmesi ve saklanması.
- **JSON Serileştirme:** [Newtonsoft.Json](https://www.newtonsoft.com/json) - Esnek JSON işleme.

## 🛠️ Proje Özellikleri

- **Kullanıcı Kayıt Sistemi:** Şifreler BCrypt ile hash'lenerek güvenli bir şekilde saklanır.
- **Kimlik Doğrulama:** Email ve şifre kontrolü ile güvenli giriş.
- **Tam CRUD Desteği:** Kullanıcı ekleme, listeleme, güncelleme ve silme işlemleri.
- **Veritabanı Migrations:** EF Core Migrations ile veritabanı şeması kolayca yönetilebilir.
- **DTO (Data Transfer Object) Kullanımı:** Veri transferi ve güvenliği için optimize edilmiş modeller.

## 📌 API Uç Noktaları (Endpoints)

### Kullanıcı İşlemleri (`/api/users`)

| İşlem | Metot | Endpoint | Açıklama |
|---|---|---|---|
| Kayıt Ol | `POST` | `/api/users/register` | Yeni bir kullanıcı oluşturur (Şifre hash'lenir). |
| Giriş Yap | `POST` | `/api/users/login` | Mevcut kullanıcı bilgilerini doğrular. |
| Tümünü Getir | `GET` | `/api/users` | Sistemdeki tüm kullanıcıları listeler. |
| ID ile Getir | `GET` | `/api/users/{id}` | Belirtilen ID'ye sahip kullanıcıyı getirir. |
| Güncelle | `PUT` | `/api/users/{id}` | Kullanıcı bilgilerini günceller. |
| Sil | `DELETE` | `/api/users/{id}` | Kullanıcıyı sistemden tamamen kaldırır. |

## ⚙️ Kurulum ve Çalıştırma

1.  **Bağımlılıkları Yükleyin:**
    ```bash
    dotnet restore
    ```

2.  **Veritabanını Güncelleyin:**
    EF Core Migrations kullanarak veritabanı dosyasını oluşturun:
    ```bash
    dotnet ef database update
    ```

3.  **Projeyi Çalıştırın:**
    ```bash
    dotnet run
    ```
    API varsayılan olarak `http://localhost:5033` (veya `https://localhost:7198`) adresinde çalışacaktır.

## 🗄️ Veritabanı Yapısı

Proje içerisinde SQLite kullanılmaktadır (`datasoftsunum.db`). Kullanıcı tablosu şunları içerir:
- `Id` (Primary Key)
- `UserName`
- `UserSurname`
- `UserMail` (Benzersiz/Unique)
- `UserNickname`
- `UserAge`
- `PasswordHash` (Hash'lenmiş parola)

---
*Bu proje bir eğitim veya sunum materyali olarak tasarlanmıştır.*
