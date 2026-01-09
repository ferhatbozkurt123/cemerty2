# Render Deployment Kılavuzu

Bu proje Render.com üzerinde Docker kullanarak deploy edilmek üzere hazırlanmıştır.

## Ön Hazırlık

### 1. GitHub Reposuna Push Etme

```bash
git add .
git commit -m "Render deployment configuration added"
git push -u origin main
```

## Render'da Deployment

### 1. Render.com'a Giriş Yapın
- https://render.com adresine gidin
- GitHub hesabınızla giriş yapın

### 2. Yeni Web Service Oluşturun
1. Dashboard'da **"New +"** butonuna tıklayın
2. **"Web Service"** seçeneğini seçin
3. GitHub reponuzu seçin: `ferhatbozkurt123/cemerty2`

### 3. Yapılandırma Ayarları

#### Temel Ayarlar:
- **Name**: `cemetery-management-api` (veya istediğiniz bir isim)
- **Region**: `Frankfurt` (veya size en yakın bölge)
- **Branch**: `main`
- **Runtime**: **Docker** seçin
- **Dockerfile Path**: `./Dockerfile`
- **Docker Build Context Directory**: `.` (nokta)

#### Plan:
- **Free** plan seçebilirsiniz (test için yeterli)

### 4. Environment Variables (Çevre Değişkenleri)

Aşağıdaki environment variables'ları ekleyin:

#### Zorunlu Değişkenler:

1. **ConnectionStrings__DefaultConnection**
   ```
   Server=tcp:ferhatbozkurt.database.windows.net,1433;Initial Catalog=mezar;Persist Security Info=False;User ID=ferhat;Password=GERÇEK_ŞİFRENİZ;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
   ```
   ⚠️ **ÖNEMLİ**: `GERÇEK_ŞİFRENİZ` yerine Azure SQL veritabanı şifrenizi yazın

2. **JwtSettings__SecretKey**
   ```
   YourSuperSecretKeyForJWTTokenGenerationThatShouldBeAtLeast32CharactersLongForSecurity
   ```

3. **JwtSettings__Issuer**
   ```
   CemeteryManagementAPI
   ```

4. **JwtSettings__Audience**
   ```
   CemeteryManagementAPI
   ```

5. **JwtSettings__ExpirationMinutes**
   ```
   60
   ```

6. **ASPNETCORE_ENVIRONMENT**
   ```
   Production
   ```

7. **ASPNETCORE_URLS**
   ```
   http://+:8080
   ```

### 5. Azure SQL Firewall Ayarları

Render'ın IP adreslerinin Azure SQL'e erişebilmesi için:

1. Azure Portal'a gidin
2. SQL Server'ınızı seçin (`ferhatbozkurt.database.windows.net`)
3. **"Firewalls and virtual networks"** bölümüne gidin
4. **"Allow Azure services and resources to access this server"** seçeneğini **ON** yapın
5. Alternatif olarak, Render'ın IP aralıklarını ekleyin:
   - Render'ın kullandığı IP aralıkları için: https://render.com/docs/static-outbound-ip-addresses

### 6. Deploy Başlatma

1. Tüm ayarları yaptıktan sonra **"Create Web Service"** butonuna tıklayın
2. Render otomatik olarak:
   - GitHub reponuzu klonlayacak
   - Docker image'ı build edecek
   - Container'ı başlatacak
   - Size bir URL verecek (örn: `https://cemetery-management-api.onrender.com`)

### 7. Deployment Durumunu İzleme

- **Logs** sekmesinden build ve deployment loglarını görebilirsiniz
- İlk deployment 5-10 dakika sürebilir
- Başarılı olduğunda yeşil "Live" durumu göreceksiniz

## API Endpoint'lerini Test Etme

Deployment tamamlandıktan sonra:

### Swagger UI
```
https://SIZIN-RENDER-URL.onrender.com/swagger/index.html
```

### Postman ile Test

1. Postman'da yeni bir environment oluşturun:
   - Name: `Render Production`
   - Variable: `baseUrl`
   - Value: `https://SIZIN-RENDER-URL.onrender.com`

2. Collection'ınızı import edin:
   - `CemeteryManagementAPI.postman_collection.json`

3. Environment'ı seçin ve test edin

### Örnek API Çağrıları

#### Health Check
```bash
curl https://SIZIN-RENDER-URL.onrender.com/swagger/index.html
```

#### Login
```bash
curl -X POST https://SIZIN-RENDER-URL.onrender.com/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@example.com",
    "password": "Admin123!"
  }'
```

## Sorun Giderme

### 1. Build Hatası
- Logs sekmesinden hata mesajlarını kontrol edin
- Dockerfile'ın doğru olduğundan emin olun

### 2. Database Connection Hatası
- Azure SQL firewall ayarlarını kontrol edin
- Connection string'in doğru olduğundan emin olun
- Azure SQL'de "Allow Azure services" seçeneğinin açık olduğunu kontrol edin

### 3. Application Crash
- Environment variables'ların doğru ayarlandığından emin olun
- Logs'dan detaylı hata mesajlarını inceleyin

### 4. 502 Bad Gateway
- Container'ın 8080 portunu dinlediğinden emin olun
- Health check path'in doğru olduğunu kontrol edin

## Otomatik Deployment

Render, GitHub reponuza her push yaptığınızda otomatik olarak yeniden deploy eder:

1. Kod değişikliği yapın
2. Git commit ve push yapın
3. Render otomatik olarak yeni versiyonu deploy eder

## Önemli Notlar

1. **Free Plan Sınırlamaları**:
   - 15 dakika inaktivite sonrası container uyur
   - İlk istek geldiğinde uyanır (30-60 saniye sürebilir)
   - Aylık 750 saat ücretsiz kullanım

2. **Güvenlik**:
   - Environment variables'ları asla kod içinde yazmayın
   - Render dashboard'dan yönetin
   - JWT SecretKey'i güçlü tutun

3. **Monitoring**:
   - Render dashboard'dan metrics'leri izleyin
   - Logs'ları düzenli kontrol edin

## Hocaya Gösterim İçin

1. Render URL'inizi alın
2. Postman collection'ını hazırlayın
3. Environment'ı Render URL'i ile güncelleyin
4. Tüm endpoint'leri test edin
5. Swagger UI'ı gösterin

### Test Senaryosu Önerisi:

1. **Auth**: Login yapın, token alın
2. **Graves**: Mezar listesi, ekleme, güncelleme
3. **Deceased**: Vefat eden kişi işlemleri
4. **Visitors**: Ziyaretçi kayıtları
5. **Payments**: Ödeme işlemleri

## Destek

Sorun yaşarsanız:
- Render Docs: https://render.com/docs
- Render Support: https://render.com/support
