# Cemetery Management API - Postman Kullanım Kılavuzu

## 📋 İçindekiler
1. [Kurulum](#kurulum)
2. [API'yi Başlatma](#apiyi-başlatma)
3. [Postman'da Kullanım](#postmanda-kullanım)
4. [Endpoint'ler](#endpointler)
5. [Örnekler](#örnekler)

## 🚀 Kurulum

### 1. Postman Collection'ı İçe Aktarma

1. Postman'ı açın
2. Sol üst köşedeki **Import** butonuna tıklayın
3. **CemeteryManagementAPI.postman_collection.json** dosyasını sürükleyip bırakın veya seçin
4. **CemeteryManagementAPI.postman_environment.json** dosyasını da aynı şekilde içe aktarın

### 2. Environment'ı Ayarlama

1. Postman'da sağ üst köşeden **Environments** sekmesine gidin
2. **Cemetery API - Local** environment'ını seçin
3. `base_url` değerinin `http://localhost:5000` olduğundan emin olun

## 🔧 API'yi Başlatma

### Yerel Ortamda Çalıştırma

```bash
cd /Users/ferhatbozkurt/CemeteryManagementAPI
dotnet run
```

API varsayılan olarak `http://localhost:5000` adresinde çalışacaktır.

### Veritabanı Bağlantısı

`appsettings.json` dosyasında veritabanı bağlantı ayarlarınızın doğru olduğundan emin olun:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp:ferhatbozkurt.database.windows.net,1433;Initial Catalog=mezar;..."
  }
}
```

## 📱 Postman'da Kullanım

### 1. İlk Giriş (Login)

**ÖNEMLİ:** API'yi kullanmaya başlamadan önce giriş yapmanız gerekir!

1. **Authentication** klasöründeki **Login** isteğini açın
2. Body kısmında email ve şifrenizi girin:
```json
{
  "email": "admin@example.com",
  "password": "Admin123!"
}
```
3. **Send** butonuna tıklayın
4. JWT token otomatik olarak `jwt_token` değişkenine kaydedilecektir

### 2. Otomatik Token Yönetimi

- Login isteği başarılı olduğunda, JWT token otomatik olarak collection değişkenlerine kaydedilir
- Diğer tüm istekler bu token'ı otomatik olarak kullanır
- Token'ın süresi dolduğunda tekrar login yapmanız gerekir

### 3. İstek Gönderme

1. İstediğiniz endpoint'i seçin
2. Gerekli parametreleri doldurun
3. **Send** butonuna tıklayın
4. Response'u inceleyin

## 📚 Endpoint'ler

### 🔐 Authentication (Kimlik Doğrulama)

| Endpoint | Method | Açıklama | Yetki |
|----------|--------|----------|-------|
| `/api/auth/login` | POST | Giriş yap ve JWT token al | Herkese açık |
| `/api/auth/register` | POST | Yeni kullanıcı kaydet | Admin |
| `/api/auth/me` | GET | Mevcut kullanıcı bilgilerini al | Giriş gerekli |
| `/api/auth/change-password` | PUT | Şifre değiştir | Giriş gerekli |

### 👥 Users (Kullanıcılar)

| Endpoint | Method | Açıklama | Yetki |
|----------|--------|----------|-------|
| `/api/users` | GET | Tüm kullanıcıları listele | Admin |
| `/api/users/{id}` | GET | Kullanıcı detayı | Admin |
| `/api/users` | POST | Yeni kullanıcı oluştur | Admin |
| `/api/users/{id}` | PUT | Kullanıcı güncelle | Admin |
| `/api/users/{id}` | DELETE | Kullanıcı sil | Admin |

### 🏞️ Plots (Parseller)

| Endpoint | Method | Açıklama | Yetki |
|----------|--------|----------|-------|
| `/api/plots` | GET | Tüm parselleri listele | Giriş gerekli |
| `/api/plots/{id}` | GET | Parsel detayı | Giriş gerekli |
| `/api/plots/available` | GET | Müsait parselleri listele | Giriş gerekli |
| `/api/plots/search` | GET | Parsel ara | Giriş gerekli |
| `/api/plots` | POST | Yeni parsel oluştur | Admin/Personnel |
| `/api/plots/{id}` | PUT | Parsel güncelle | Admin/Personnel |

### ⚰️ Burials (Defin İşlemleri)

| Endpoint | Method | Açıklama | Yetki |
|----------|--------|----------|-------|
| `/api/burials` | GET | Tüm defin kayıtlarını listele | Giriş gerekli |
| `/api/burials/{id}` | GET | Defin kaydı detayı | Giriş gerekli |
| `/api/burials/search` | GET | Defin kaydı ara | Giriş gerekli |
| `/api/burials` | POST | Yeni defin kaydı oluştur | Admin/Personnel |
| `/api/burials/{id}` | PUT | Defin kaydı güncelle | Admin/Personnel |
| `/api/burials/{id}/upload` | POST | Belge yükle | Admin/Personnel |

### 💰 Sales (Satışlar)

| Endpoint | Method | Açıklama | Yetki |
|----------|--------|----------|-------|
| `/api/sales` | GET | Tüm satışları listele | Giriş gerekli |
| `/api/sales/{id}` | GET | Satış detayı | Giriş gerekli |
| `/api/sales` | POST | Yeni satış kaydı oluştur | Admin/Personnel |
| `/api/sales/ownership/{plotId}` | GET | Parsel sahiplik bilgisi | Giriş gerekli |

### 🔧 Maintenance (Bakım)

| Endpoint | Method | Açıklama | Yetki |
|----------|--------|----------|-------|
| `/api/maintenance` | GET | Tüm bakım görevlerini listele | Giriş gerekli |
| `/api/maintenance/{id}` | GET | Bakım görevi detayı | Giriş gerekli |
| `/api/maintenance` | POST | Yeni bakım görevi oluştur | Giriş gerekli |
| `/api/maintenance/{id}/assign` | PUT | Görevi personele ata | Admin/Personnel |
| `/api/maintenance/{id}/status` | PUT | Görev durumunu güncelle | Admin/Personnel |

### 📊 Reports (Raporlar)

| Endpoint | Method | Açıklama | Yetki |
|----------|--------|----------|-------|
| `/api/reports/inventory` | GET | Envanter raporu | Admin/Personnel |
| `/api/reports/burials/yearly` | GET | Yıllık defin raporu | Admin/Personnel |
| `/api/reports/maintenance` | GET | Bakım raporu | Admin/Personnel |

## 💡 Örnekler

### Örnek 1: Giriş Yapma

```http
POST http://localhost:5000/api/auth/login
Content-Type: application/json

{
  "email": "admin@example.com",
  "password": "Admin123!"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "userID": 1,
  "fullName": "Admin User",
  "email": "admin@example.com",
  "userRole": 0
}
```

### Örnek 2: Müsait Parselleri Listeleme

```http
GET http://localhost:5000/api/plots/available
Authorization: Bearer {{jwt_token}}
```

**Response:**
```json
[
  {
    "plotID": 1,
    "blockNumber": "A",
    "parcelNumber": "101",
    "plotType": 1,
    "status": 0,
    "location": "North Section, Row 5",
    "size": "2x3 meters"
  }
]
```

### Örnek 3: Yeni Defin Kaydı Oluşturma

```http
POST http://localhost:5000/api/burials
Authorization: Bearer {{jwt_token}}
Content-Type: application/json

{
  "plotID": 1,
  "deceasedName": "John Doe",
  "deceasedTCKN": "12345678901",
  "dateOfBirth": "1950-01-15",
  "dateOfDeath": "2024-12-01",
  "burialDate": "2024-12-05",
  "nextOfKinID": 2,
  "deathCertificatePath": "/documents/death_cert_123.pdf",
  "burialPermitPath": "/documents/burial_permit_123.pdf"
}
```

### Örnek 4: Parsel Arama

```http
GET http://localhost:5000/api/plots/search?blockNumber=A&plotType=1&status=0
Authorization: Bearer {{jwt_token}}
```

### Örnek 5: Envanter Raporu Alma

```http
GET http://localhost:5000/api/reports/inventory
Authorization: Bearer {{jwt_token}}
```

**Response:**
```json
{
  "totalPlots": 100,
  "availablePlots": 45,
  "occupiedPlots": 30,
  "soldPlots": 20,
  "reservedPlots": 5,
  "plotsByType": {
    "0": 40,
    "1": 50,
    "2": 10
  },
  "plotsByStatus": {
    "0": 45,
    "1": 5,
    "2": 30,
    "3": 20
  }
}
```

## 🔢 Enum Değerleri

### UserRole (Kullanıcı Rolü)
- `0` = Admin
- `1` = Personnel (Personel)
- `2` = Citizen (Vatandaş)

### PlotType (Parsel Tipi)
- `0` = Single (Tek Kişilik)
- `1` = Family (Aile)
- `2` = Child (Çocuk)

### PlotStatus (Parsel Durumu)
- `0` = Available (Müsait)
- `1` = Reserved (Rezerve)
- `2` = Occupied (Dolu)
- `3` = Sold (Satılmış)

### ServiceType (Hizmet Tipi)
- `0` = Cleaning (Temizlik)
- `1` = Repair (Onarım)
- `2` = Landscaping (Peyzaj)
- `3` = Other (Diğer)

### TaskStatus (Görev Durumu)
- `0` = Pending (Beklemede)
- `1` = Started (Başladı)
- `2` = Completed (Tamamlandı)
- `3` = Cancelled (İptal Edildi)

## ⚠️ Önemli Notlar

1. **Token Süresi:** JWT token'ın süresi 60 dakikadır. Süre dolduktan sonra tekrar login yapmanız gerekir.

2. **Yetkilendirme:** Bazı endpoint'ler sadece Admin veya Personnel rolündeki kullanıcılar tarafından kullanılabilir.

3. **Dosya Yükleme:** Belge yükleme işlemleri için `multipart/form-data` formatı kullanılır.

4. **Tarih Formatı:** Tüm tarihler ISO 8601 formatında olmalıdır (örn: `2024-12-01`).

5. **HTTPS:** Production ortamında mutlaka HTTPS kullanın.

## 🐛 Sorun Giderme

### Token Hatası
Eğer "Unauthorized" hatası alıyorsanız:
1. Login endpoint'ini kullanarak yeni bir token alın
2. Token'ın doğru kaydedildiğinden emin olun
3. Environment'ın doğru seçildiğinden emin olun

### Bağlantı Hatası
Eğer API'ye bağlanamıyorsanız:
1. API'nin çalıştığından emin olun (`dotnet run`)
2. `base_url` değerinin doğru olduğundan emin olun
3. Firewall ayarlarınızı kontrol edin

### Validation Hatası
Eğer validation hatası alıyorsanız:
1. Gönderdiğiniz JSON formatının doğru olduğundan emin olun
2. Zorunlu alanların dolu olduğundan emin olun
3. Enum değerlerinin doğru olduğundan emin olun

## 📞 Destek

Herhangi bir sorunuz veya sorununuz varsa, lütfen proje sahibiyle iletişime geçin.

---

**Son Güncelleme:** 2024-12-21
**API Versiyonu:** 1.0
