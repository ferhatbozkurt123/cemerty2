# 🪦 Cemetery Management API - Postman Collection

Bu repository, Cemetery Management API için hazırlanmış kapsamlı bir Postman koleksiyonunu içerir.

## 📦 İçerik

- **CemeteryManagementAPI.postman_collection.json** - Tüm API endpoint'lerini içeren Postman koleksiyonu
- **CemeteryManagementAPI.postman_environment.json** - Yerel geliştirme ortamı için environment dosyası
- **POSTMAN_KULLANIM_KILAVUZU.md** - Detaylı Türkçe kullanım kılavuzu

## 🚀 Hızlı Başlangıç

### 1. Postman'a İçe Aktarma

```bash
# Postman'ı açın ve şu dosyaları import edin:
- CemeteryManagementAPI.postman_collection.json
- CemeteryManagementAPI.postman_environment.json
```

### 2. API'yi Başlatma

```bash
cd /Users/ferhatbozkurt/CemeteryManagementAPI
dotnet run
```

### 3. İlk İstek

1. **Cemetery API - Local** environment'ını seçin
2. **Authentication > Login** isteğini açın
3. Email ve şifrenizi girin
4. **Send** butonuna tıklayın
5. JWT token otomatik olarak kaydedilecektir

## 📋 Özellikler

✅ **Otomatik Token Yönetimi** - Login sonrası JWT token otomatik olarak kaydedilir  
✅ **Tüm Endpoint'ler** - 40+ endpoint tam desteği  
✅ **Kategorize Edilmiş** - 7 ana kategoride düzenlenmiş istekler  
✅ **Örnek Veriler** - Her istek için hazır örnek body'ler  
✅ **Dokümantasyon** - Her endpoint için açıklayıcı notlar  
✅ **Environment Desteği** - Kolay ortam değiştirme  

## 📚 Endpoint Kategorileri

1. **Authentication** - Giriş, kayıt, şifre değiştirme
2. **Users** - Kullanıcı yönetimi (Admin)
3. **Plots** - Parsel yönetimi
4. **Burials** - Defin kayıtları
5. **Sales** - Satış işlemleri
6. **Maintenance** - Bakım görevleri
7. **Reports** - Raporlama

## 🔐 Yetkilendirme

API, JWT (JSON Web Token) tabanlı kimlik doğrulama kullanır:

- **Herkese Açık:** Login endpoint'i
- **Giriş Gerekli:** Çoğu GET endpoint'i
- **Admin/Personnel:** POST, PUT, DELETE işlemleri
- **Sadece Admin:** Kullanıcı yönetimi

## 📖 Detaylı Dokümantasyon

Detaylı kullanım talimatları, örnekler ve sorun giderme için [POSTMAN_KULLANIM_KILAVUZU.md](POSTMAN_KULLANIM_KILAVUZU.md) dosyasına bakın.

## 🔢 Enum Referansı

### UserRole
- `0` = Admin
- `1` = Personnel
- `2` = Citizen

### PlotStatus
- `0` = Available
- `1` = Reserved
- `2` = Occupied
- `3` = Sold

### PlotType
- `0` = Single
- `1` = Family
- `2` = Child

### ServiceType
- `0` = Cleaning
- `1` = Repair
- `2` = Landscaping
- `3` = Other

### TaskStatus
- `0` = Pending
- `1` = Started
- `2` = Completed
- `3` = Cancelled

## 🌐 Environment Değişkenleri

| Değişken | Açıklama | Varsayılan Değer |
|----------|----------|------------------|
| `base_url` | API base URL | `http://localhost:5000` |
| `jwt_token` | JWT authentication token | (otomatik doldurulur) |

## 💡 İpuçları

1. **İlk olarak login yapın** - Diğer endpoint'leri kullanmadan önce
2. **Environment'ı seçin** - Sağ üst köşeden "Cemetery API - Local" seçin
3. **Token otomatik kaydedilir** - Login sonrası manuel token girişi gerekmez
4. **Örnek verileri kullanın** - Her istek için hazır örnekler mevcut
5. **Enum değerlerini kontrol edin** - Sayısal değerleri doğru kullanın

## 🛠️ Geliştirme

### Production Environment Ekleme

Production için yeni bir environment oluşturun:

```json
{
  "name": "Cemetery API - Production",
  "values": [
    {
      "key": "base_url",
      "value": "https://your-production-url.com",
      "enabled": true
    }
  ]
}
```

### Custom Scripts

Collection'daki test scriptleri:

```javascript
// Login sonrası token kaydetme
if (pm.response.code === 200) {
    var jsonData = pm.response.json();
    pm.collectionVariables.set("jwt_token", jsonData.token);
}
```

## 📝 Notlar

- API .NET 8 ile geliştirilmiştir
- Azure SQL Database kullanır
- JWT token süresi 60 dakikadır
- Tüm tarihler ISO 8601 formatındadır

## 🐛 Sorun Bildirme

Herhangi bir sorun veya öneri için lütfen issue açın.

## 📄 Lisans

Bu proje MIT lisansı altında lisanslanmıştır.

---

**Hazırlayan:** Ferhat Bozkurt  
**Tarih:** 2024-12-21  
**API Versiyonu:** 1.0
