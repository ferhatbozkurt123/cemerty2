# 🐳 Cemetery Management API - Docker

Docker container yapısında çalışan Cemetery Management API projesi.

## 🚀 Hızlı Başlangıç

### 1. Veritabanı Şifresini Güncelleyin

`docker-compose.yml` dosyasında `YOUR_PASSWORD_HERE` kısmını gerçek şifrenizle değiştirin.

### 2. Container'ı Başlatın

```bash
docker-compose up -d
```

### 3. API'ye Erişin

- **Swagger UI**: http://localhost:8080/swagger
- **API Base URL**: http://localhost:8080

### 4. Postman ile Test Edin

1. `CemeteryManagementAPI.postman_environment_docker.json` dosyasını Postman'a import edin
2. Environment olarak "Cemetery API - Docker" seçin
3. Login endpoint'ini çağırın
4. Diğer endpoint'leri test edin!

## 📦 Dosya Yapısı

```
CemeteryManagementAPI/
├── Dockerfile                                      # Docker image tanımı
├── docker-compose.yml                              # Container orchestration
├── .dockerignore                                   # Build'den hariç tutulan dosyalar
├── DOCKER_KULLANIM_KILAVUZU.md                    # Detaylı Docker kılavuzu
├── CemeteryManagementAPI.postman_collection.json  # Postman koleksiyonu
├── CemeteryManagementAPI.postman_environment_docker.json  # Docker environment
└── ...
```

## 🔧 Temel Komutlar

```bash
# Container'ı başlat
docker-compose up -d

# Logları görüntüle
docker-compose logs -f

# Container'ı durdur
docker-compose down

# Yeniden build et
docker-compose up -d --build

# Durum kontrol
docker-compose ps
```

## 📚 Detaylı Dokümantasyon

- **Docker Kullanımı**: [DOCKER_KULLANIM_KILAVUZU.md](DOCKER_KULLANIM_KILAVUZU.md)
- **Postman Kullanımı**: [POSTMAN_KULLANIM_KILAVUZU.md](POSTMAN_KULLANIM_KILAVUZU.md)
- **Postman README**: [POSTMAN_README.md](POSTMAN_README.md)

## 🎯 Özellikler

✅ Multi-stage Docker build (optimize edilmiş)  
✅ Docker Compose ile kolay yönetim  
✅ Environment variables ile yapılandırma  
✅ Volume mapping (dosya yükleme desteği)  
✅ Otomatik restart  
✅ Production-ready yapılandırma  
✅ Postman ile kapsamlı test koleksiyonu  

## 🌐 Port Yapılandırması

| Servis | Port | Açıklama |
|--------|------|----------|
| API | 8080 | HTTP endpoint |

## 🔐 Environment Variables

| Değişken | Açıklama |
|----------|----------|
| `ASPNETCORE_ENVIRONMENT` | Çalışma ortamı (Production) |
| `ASPNETCORE_URLS` | API URL (http://+:8080) |
| `ConnectionStrings__DefaultConnection` | Azure SQL bağlantı string'i |
| `JwtSettings__*` | JWT yapılandırması |

## 📊 Postman Test Kategorileri

1. **Authentication** - Login, Register, Profile
2. **Users** - Kullanıcı CRUD işlemleri
3. **Plots** - Parsel yönetimi
4. **Burials** - Defin kayıtları
5. **Sales** - Satış işlemleri
6. **Maintenance** - Bakım görevleri
7. **Reports** - Raporlama

## 🐛 Sorun Giderme

### Container başlamıyor?
```bash
docker-compose logs
```

### Port kullanımda?
`docker-compose.yml` dosyasında port'u değiştirin:
```yaml
ports:
  - "9000:8080"
```

### Veritabanına bağlanamıyor?
- Azure SQL firewall kurallarını kontrol edin
- Bağlantı string'ini doğrulayın

## 🎓 Hocaya Sunum Senaryosu

### 1. Docker Build ve Run
```bash
# Build
docker-compose build

# Run
docker-compose up -d

# Status
docker-compose ps
docker-compose logs
```

### 2. Swagger UI Gösterimi
Tarayıcıda: http://localhost:8080/swagger

### 3. Postman Testleri
- Environment: "Cemetery API - Docker"
- Login → Token otomatik kaydedilir
- Diğer endpoint'leri test et

### 4. Container Yönetimi
```bash
# Durdur
docker-compose down

# Yeniden başlat
docker-compose up -d
```

## 📝 Teknik Detaylar

- **Base Image**: mcr.microsoft.com/dotnet/aspnet:8.0
- **Build Image**: mcr.microsoft.com/dotnet/sdk:8.0
- **Multi-stage Build**: Optimize edilmiş image boyutu
- **Port**: 8080
- **Restart Policy**: unless-stopped

## 🔒 Güvenlik Notları

- Production'da mutlaka güçlü JWT secret key kullanın
- Veritabanı şifrelerini environment variable olarak saklayın
- Azure SQL firewall kurallarını dikkatli yapılandırın
- HTTPS kullanımı için reverse proxy (nginx/traefik) ekleyin

## 📄 Lisans

MIT License

---

**Hazırlayan**: Ferhat Bozkurt  
**Tarih**: 2024-01-10  
**Versiyon**: 1.0
