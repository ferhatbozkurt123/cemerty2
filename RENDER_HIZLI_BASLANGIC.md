# 🚀 Render Deployment - Hızlı Başlangıç

## ✅ Tamamlanan Adımlar

1. ✅ Proje GitHub'a push edildi: https://github.com/ferhatbozkurt123/cemerty2
2. ✅ Docker yapılandırması hazır
3. ✅ Render.yaml dosyası oluşturuldu
4. ✅ Postman environment dosyası hazır

## 📋 Şimdi Yapmanız Gerekenler

### 1️⃣ Render.com'a Giriş Yapın

1. https://render.com adresine gidin
2. **"Get Started for Free"** veya **"Sign In"** butonuna tıklayın
3. **GitHub** ile giriş yapın
4. GitHub hesabınızı bağlayın (izin verin)

### 2️⃣ Yeni Web Service Oluşturun

1. Render Dashboard'da sağ üstteki **"New +"** butonuna tıklayın
2. **"Web Service"** seçeneğini seçin
3. GitHub reponuzu bulun ve seçin: **`cemerty2`**
4. **"Connect"** butonuna tıklayın

### 3️⃣ Yapılandırma Ayarları

Aşağıdaki ayarları yapın:

#### Temel Bilgiler:
- **Name**: `cemetery-management-api` (veya istediğiniz isim)
- **Region**: `Frankfurt` (Avrupa için en yakın)
- **Branch**: `main`

#### Build Ayarları:
- **Runtime**: ⚠️ **ÖNEMLİ: "Docker" seçin** (bu çok önemli!)
- **Dockerfile Path**: `./Dockerfile`
- **Docker Build Context Directory**: `.` (sadece nokta)

#### Instance Ayarları:
- **Instance Type**: `Free` (test için yeterli)

### 4️⃣ Environment Variables Ekleyin

**"Advanced"** butonuna tıklayın ve aşağıdaki environment variables'ları ekleyin:

#### ⚠️ ÖNEMLİ: Aşağıdaki değişkenleri TEK TEK ekleyin:

1. **Key**: `ConnectionStrings__DefaultConnection`
   **Value**: 
   ```
   Server=tcp:ferhatbozkurt.database.windows.net,1433;Initial Catalog=mezar;Persist Security Info=False;User ID=ferhat;Password=GERÇEK_ŞİFRENİZİ_BURAYA_YAZIN;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
   ```
   ⚠️ **GERÇEK_ŞİFRENİZİ_BURAYA_YAZIN** yerine Azure SQL şifrenizi yazın!

2. **Key**: `JwtSettings__SecretKey`
   **Value**: 
   ```
   YourSuperSecretKeyForJWTTokenGenerationThatShouldBeAtLeast32CharactersLongForSecurity
   ```

3. **Key**: `JwtSettings__Issuer`
   **Value**: `CemeteryManagementAPI`

4. **Key**: `JwtSettings__Audience`
   **Value**: `CemeteryManagementAPI`

5. **Key**: `JwtSettings__ExpirationMinutes`
   **Value**: `60`

6. **Key**: `ASPNETCORE_ENVIRONMENT`
   **Value**: `Production`

7. **Key**: `ASPNETCORE_URLS`
   **Value**: `http://+:8080`

### 5️⃣ Azure SQL Firewall Ayarları

⚠️ **ÇOK ÖNEMLİ**: Render'ın veritabanınıza erişebilmesi için:

1. Azure Portal'a gidin (https://portal.azure.com)
2. SQL Server'ınızı bulun: `ferhatbozkurt.database.windows.net`
3. Sol menüden **"Networking"** veya **"Firewalls and virtual networks"** seçin
4. **"Allow Azure services and resources to access this server"** seçeneğini **ON** yapın
5. **"Save"** butonuna tıklayın

### 6️⃣ Deploy Başlatın

1. Tüm ayarları kontrol edin
2. En alttaki **"Create Web Service"** butonuna tıklayın
3. Render otomatik olarak build ve deploy işlemini başlatacak

### 7️⃣ Deployment'ı İzleyin

- **Logs** sekmesinden build sürecini izleyebilirsiniz
- İlk deployment **5-10 dakika** sürebilir
- Başarılı olduğunda üstte **yeşil "Live"** durumu göreceksiniz
- URL'iniz şu formatta olacak: `https://cemetery-management-api.onrender.com`

## 🧪 Test Etme

### Swagger UI ile Test:

1. Render'dan aldığınız URL'e gidin
2. Sonuna `/swagger/index.html` ekleyin
3. Örnek: `https://cemetery-management-api.onrender.com/swagger/index.html`

### Postman ile Test:

1. Postman'ı açın
2. **Environments** sekmesine gidin
3. **Import** butonuna tıklayın
4. `CemeteryManagementAPI.postman_environment_render.json` dosyasını import edin
5. Environment'ı açın ve `baseUrl` değerini Render URL'iniz ile değiştirin:
   ```
   https://SIZIN-RENDER-URL.onrender.com
   ```
6. **Collections** sekmesinde `CemeteryManagementAPI.postman_collection.json` dosyasını import edin
7. Environment'ı seçin (sağ üstten)
8. Test etmeye başlayın!

## 🎓 Hocaya Gösterim İçin Test Senaryosu

### 1. Auth (Kimlik Doğrulama)
- **POST** `/api/auth/login` - Giriş yapın
- Token'ı kopyalayın
- Diğer isteklerde kullanın

### 2. Graves (Mezarlar)
- **GET** `/api/graves` - Tüm mezarları listele
- **POST** `/api/graves` - Yeni mezar ekle
- **GET** `/api/graves/{id}` - Belirli mezarı getir
- **PUT** `/api/graves/{id}` - Mezar güncelle
- **DELETE** `/api/graves/{id}` - Mezar sil

### 3. Deceased (Vefat Edenler)
- **GET** `/api/deceased` - Tüm kayıtları listele
- **POST** `/api/deceased` - Yeni kayıt ekle
- **GET** `/api/deceased/{id}` - Belirli kaydı getir
- **PUT** `/api/deceased/{id}` - Kayıt güncelle

### 4. Visitors (Ziyaretçiler)
- **GET** `/api/visitors` - Ziyaretçi kayıtları
- **POST** `/api/visitors` - Yeni ziyaret kaydı

### 5. Payments (Ödemeler)
- **GET** `/api/payments` - Ödeme kayıtları
- **POST** `/api/payments` - Yeni ödeme kaydı

## ⚠️ Önemli Notlar

### Free Plan Hakkında:
- ✅ Tamamen ücretsiz
- ⚠️ 15 dakika inaktivite sonrası uyur
- ⏱️ İlk istek geldiğinde uyanır (30-60 saniye sürebilir)
- 📊 Aylık 750 saat ücretsiz kullanım

### İlk İstek Yavaş Olabilir:
- Free plan'da service uyuduğunda ilk istek yavaş olabilir
- Hocaya gösterirken önce bir istek yapın (uyandırın)
- Sonra testlere başlayın

## 🐛 Sorun Giderme

### Build Hatası:
- Logs'dan hatayı kontrol edin
- Docker seçeneğinin seçili olduğundan emin olun

### Database Connection Hatası:
- Azure SQL firewall ayarlarını kontrol edin
- Connection string'in doğru olduğundan emin olun
- Şifrenin doğru olduğunu kontrol edin

### 502 Bad Gateway:
- Service'in başlatılmasını bekleyin (ilk deployment uzun sürebilir)
- Logs'dan hatayı kontrol edin

## 📞 Yardım

Sorun yaşarsanız:
- Detaylı kılavuz: `RENDER_DEPLOYMENT.md` dosyasını okuyun
- Render Docs: https://render.com/docs
- Render Community: https://community.render.com

## ✅ Checklist

- [ ] Render.com'a giriş yaptım
- [ ] Web Service oluşturdum
- [ ] Docker runtime seçtim
- [ ] Environment variables ekledim
- [ ] Azure SQL firewall ayarlarını yaptım
- [ ] Deploy başlattım
- [ ] Swagger UI'da test ettim
- [ ] Postman'da test ettim
- [ ] Hocaya gösterime hazırım! 🎉
