# 🐳 Cemetery Management API - Docker Deployment Guide

## 📋 İçindekiler
1. [Gereksinimler](#gereksinimler)
2. [Docker ile Çalıştırma](#docker-ile-çalıştırma)
3. [Docker Compose ile Çalıştırma](#docker-compose-ile-çalıştırma)
4. [Postman ile Test Etme](#postman-ile-test-etme)
5. [Yapılandırma](#yapılandırma)
6. [Sorun Giderme](#sorun-giderme)

---

## 🔧 Gereksinimler

- **Docker Desktop** (Mac/Windows) veya **Docker Engine** (Linux)
- **Docker Compose** (genellikle Docker Desktop ile birlikte gelir)
- **Postman** (API testleri için)

### Docker Kurulumu Kontrolü

```bash
# Docker versiyonunu kontrol edin
docker --version

# Docker Compose versiyonunu kontrol edin
docker-compose --version
```

Beklenen çıktı:
```
Docker version 24.0.0 veya üzeri
Docker Compose version 2.0.0 veya üzeri
```

---

## 🚀 Docker ile Çalıştırma

### Yöntem 1: Docker Build ve Run (Manuel)

#### 1. Docker Image Oluşturma

```bash
cd /Users/ferhatbozkurt/CemeteryManagementAPI

# Docker image'ı build edin
docker build -t cemetery-api:latest .
```

Bu işlem birkaç dakika sürebilir. İlk build'de tüm bağımlılıklar indirilir.

#### 2. Container'ı Çalıştırma

```bash
# Container'ı çalıştırın
docker run -d \
  --name cemetery-api \
  -p 8080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e "ConnectionStrings__DefaultConnection=Server=tcp:ferhatbozkurt.database.windows.net,1433;Initial Catalog=mezar;Persist Security Info=False;User ID=ferhat;Password=YOUR_PASSWORD;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;" \
  cemetery-api:latest
```

**ÖNEMLİ:** `YOUR_PASSWORD` kısmını gerçek veritabanı şifrenizle değiştirin!

#### 3. Container Durumunu Kontrol Etme

```bash
# Çalışan container'ları listeleyin
docker ps

# Container loglarını görüntüleyin
docker logs cemetery-api

# Canlı log takibi
docker logs -f cemetery-api
```

#### 4. Container'ı Durdurma ve Silme

```bash
# Container'ı durdurun
docker stop cemetery-api

# Container'ı silin
docker rm cemetery-api

# Image'ı silin (isteğe bağlı)
docker rmi cemetery-api:latest
```

---

## 🎯 Docker Compose ile Çalıştırma (ÖNERİLEN)

Docker Compose, container yönetimini çok daha kolay hale getirir.

### 1. Yapılandırma Dosyasını Düzenleme

`docker-compose.yml` dosyasını açın ve veritabanı şifresini güncelleyin:

```yaml
environment:
  - ConnectionStrings__DefaultConnection=Server=tcp:ferhatbozkurt.database.windows.net,1433;Initial Catalog=mezar;Persist Security Info=False;User ID=ferhat;Password=GERÇEK_ŞİFRENİZ;...
```

### 2. Container'ı Başlatma

```bash
cd /Users/ferhatbozkurt/CemeteryManagementAPI

# Container'ı arka planda başlatın
docker-compose up -d
```

İlk çalıştırmada image build edilecektir.

### 3. Durumu Kontrol Etme

```bash
# Container durumunu kontrol edin
docker-compose ps

# Logları görüntüleyin
docker-compose logs

# Canlı log takibi
docker-compose logs -f
```

### 4. Container'ı Durdurma

```bash
# Container'ı durdurun
docker-compose down

# Container'ı durdurun ve volume'leri silin
docker-compose down -v
```

### 5. Yeniden Build Etme

Kod değişikliği yaptıysanız:

```bash
# Yeniden build edin ve başlatın
docker-compose up -d --build
```

---

## 📱 Postman ile Test Etme

### 1. Docker Environment'ı İçe Aktarma

1. **Postman'ı açın**
2. **Import** butonuna tıklayın
3. **`CemeteryManagementAPI.postman_environment_docker.json`** dosyasını içe aktarın

### 2. Environment'ı Seçme

1. Sağ üst köşeden **"Cemetery API - Docker"** environment'ını seçin
2. Göz ikonuna tıklayarak kontrol edin:
   - `base_url` = `http://localhost:8080` ✓

### 3. API'yi Test Etme

#### Test 1: Health Check (Tarayıcıda)

```
http://localhost:8080/swagger
```

Swagger UI açılmalıdır.

#### Test 2: Login (Postman'da)

1. **Authentication > Login** isteğini açın
2. **Environment'ın "Cemetery API - Docker" olduğundan emin olun**
3. **Send** butonuna tıklayın

Beklenen sonuç:
```json
{
  "token": "eyJhbGc...",
  "userID": 1,
  "fullName": "Admin User",
  "email": "admin@example.com",
  "userRole": 0
}
```

#### Test 3: Diğer Endpoint'ler

Token otomatik kaydedildikten sonra tüm endpoint'leri test edebilirsiniz:

- ✅ Users > Get All Users
- ✅ Plots > Get Available Plots
- ✅ Reports > Get Inventory Report
- ✅ vb.

---

## ⚙️ Yapılandırma

### Environment Variables (Ortam Değişkenleri)

Docker container'da kullanılan önemli environment variables:

| Değişken | Açıklama | Varsayılan |
|----------|----------|------------|
| `ASPNETCORE_ENVIRONMENT` | Çalışma ortamı | `Production` |
| `ASPNETCORE_URLS` | API URL'i | `http://+:8080` |
| `ConnectionStrings__DefaultConnection` | Veritabanı bağlantı string'i | (Azure SQL) |
| `JwtSettings__SecretKey` | JWT secret key | (appsettings.json'dan) |
| `JwtSettings__ExpirationMinutes` | Token süresi (dakika) | `60` |

### Port Yapılandırması

Varsayılan olarak API **port 8080** üzerinde çalışır. Farklı bir port kullanmak için:

**docker-compose.yml:**
```yaml
ports:
  - "9000:8080"  # Host:Container
```

**Postman Environment:**
```json
{
  "key": "base_url",
  "value": "http://localhost:9000"
}
```

### Volume Mapping (Dosya Yükleme)

Yüklenen dosyalar için volume mapping:

```yaml
volumes:
  - ./uploads:/app/uploads
```

Bu sayede yüklenen dosyalar host makinenizde `./uploads` klasöründe saklanır.

---

## 🐛 Sorun Giderme

### Sorun 1: Container Başlamıyor

**Kontrol:**
```bash
docker-compose logs
```

**Olası Çözümler:**
- Port 8080 kullanımda mı? Başka bir port deneyin
- Veritabanı bağlantı string'i doğru mu?
- Docker Desktop çalışıyor mu?

### Sorun 2: Veritabanına Bağlanamıyor

**Hata:**
```
Cannot connect to SQL Server
```

**Çözüm:**
1. Azure SQL firewall kurallarını kontrol edin
2. Container'ın IP adresini Azure SQL'e ekleyin
3. Bağlantı string'ini kontrol edin

**Azure SQL Firewall Kuralı Ekleme:**
```bash
# Azure CLI ile
az sql server firewall-rule create \
  --resource-group YOUR_RESOURCE_GROUP \
  --server ferhatbozkurt \
  --name AllowDocker \
  --start-ip-address 0.0.0.0 \
  --end-ip-address 0.0.0.0
```

### Sorun 3: Postman'da "Could not get response"

**Kontrol:**
1. Container çalışıyor mu?
   ```bash
   docker ps
   ```

2. Doğru environment seçili mi?
   - "Cemetery API - Docker" seçili olmalı

3. URL doğru mu?
   - `http://localhost:8080` olmalı

4. Container loglarını kontrol edin:
   ```bash
   docker-compose logs -f
   ```

### Sorun 4: "Unauthorized" Hatası

**Çözüm:**
1. Önce Login endpoint'ini çağırın
2. Token otomatik kaydedilecek
3. Diğer endpoint'leri deneyin

### Sorun 5: Build Hatası

**Hata:**
```
Error during build
```

**Çözüm:**
```bash
# Cache'i temizleyip yeniden build edin
docker-compose build --no-cache

# Veya
docker build --no-cache -t cemetery-api:latest .
```

---

## 📊 Yararlı Docker Komutları

### Container Yönetimi

```bash
# Tüm container'ları listele
docker ps -a

# Container'a shell ile bağlan
docker exec -it cemetery-api /bin/bash

# Container kaynak kullanımını görüntüle
docker stats cemetery-api

# Container'ı yeniden başlat
docker restart cemetery-api
```

### Image Yönetimi

```bash
# Tüm image'ları listele
docker images

# Kullanılmayan image'ları temizle
docker image prune

# Belirli bir image'ı sil
docker rmi cemetery-api:latest
```

### Log Yönetimi

```bash
# Son 100 satır log
docker logs --tail 100 cemetery-api

# Son 10 dakikanın logları
docker logs --since 10m cemetery-api

# Belirli bir zamandan itibaren
docker logs --since 2024-01-10T00:00:00 cemetery-api
```

### Temizlik

```bash
# Durmuş tüm container'ları sil
docker container prune

# Kullanılmayan tüm image'ları sil
docker image prune -a

# Tüm sistem temizliği (DİKKATLİ!)
docker system prune -a --volumes
```

---

## 🎓 Hocaya Sunum İçin Checklist

### ✅ Hazırlık

- [ ] Docker Desktop kurulu ve çalışıyor
- [ ] Postman kurulu
- [ ] Tüm dosyalar mevcut (Dockerfile, docker-compose.yml, vb.)
- [ ] Veritabanı bağlantı bilgileri güncel

### ✅ Demo Adımları

1. **Docker Build:**
   ```bash
   docker-compose build
   ```

2. **Container Başlatma:**
   ```bash
   docker-compose up -d
   ```

3. **Durum Kontrolü:**
   ```bash
   docker-compose ps
   docker-compose logs
   ```

4. **Swagger UI Gösterimi:**
   - Tarayıcıda: `http://localhost:8080/swagger`

5. **Postman Testleri:**
   - Environment: "Cemetery API - Docker"
   - Login endpoint'i
   - Diğer endpoint'ler (Users, Plots, Reports, vb.)

6. **Container Yönetimi:**
   ```bash
   docker-compose down
   docker-compose up -d
   ```

### ✅ Gösterilecek Özellikler

- ✅ Multi-stage Docker build (optimize edilmiş image boyutu)
- ✅ Environment variables ile yapılandırma
- ✅ Volume mapping (dosya yükleme)
- ✅ Port mapping
- ✅ Container orchestration (docker-compose)
- ✅ Logging ve monitoring
- ✅ Postman ile kapsamlı API testleri

---

## 📝 Notlar

- Container içinde API **port 8080** üzerinde çalışır
- Production ortamında Swagger otomatik aktif
- JWT token süresi 60 dakika
- Yüklenen dosyalar `./uploads` klasöründe saklanır
- Container her zaman yeniden başlatılır (`restart: unless-stopped`)

---

## 📞 Destek

Herhangi bir sorunuz veya sorununuz varsa:
1. Container loglarını kontrol edin: `docker-compose logs`
2. Bu dokümandaki sorun giderme bölümüne bakın
3. Proje sahibiyle iletişime geçin

---

**Hazırlayan:** Ferhat Bozkurt  
**Tarih:** 2024-01-10  
**Docker Versiyonu:** 24.0+  
**API Versiyonu:** 1.0
