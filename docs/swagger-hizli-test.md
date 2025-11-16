# Swagger Hızlı Test Rehberi

Bu rehber Swagger UI'da hızlıca test yapmak için hazırlanmıştır.

## 🚀 Hızlı Başlangıç

1. Uygulamayı başlatın: `dotnet run`
2. Tarayıcıda açın: `http://localhost:5062/swagger` veya `https://localhost:7269/swagger`

## ✅ GET Testleri

### Test 1: Tüm Task'ları Listele
- **Endpoint:** `GET /api/tasks`
- **Adımlar:**
  1. Endpoint'i bulun
  2. "Try it out" → "Execute"
- **Beklenen:** `200 OK` + Task listesi (başlangıçta boş olabilir)

### Test 2: ID ile Task Getir
- **Endpoint:** `GET /api/tasks/{id}`
- **Adımlar:**
  1. "Try it out"
  2. `id` = `1` girin
  3. "Execute"
- **Beklenen:** 
  - Task varsa: `200 OK` + Task detayları
  - Task yoksa: `404 Not Found`

## ➕ POST Testleri

### Test 3: Basit Task Oluştur
- **Endpoint:** `POST /api/tasks`
- **Request Body:**
```json
{
  "title": "Test Task"
}
```
- **Beklenen:** `201 Created` + Oluşturulan task

### Test 4: Detaylı Task Oluştur
- **Endpoint:** `POST /api/tasks`
- **Request Body:**
```json
{
  "title": "Önemli Görev",
  "description": "Bu görev çok önemli",
  "dueDate": "2024-12-31T23:59:59Z"
}
```
- **Beklenen:** `201 Created` + Tüm alanlar dolu task

### Test 5: Validation Testi - Title Eksik
- **Endpoint:** `POST /api/tasks`
- **Request Body:**
```json
{
  "description": "Title yok"
}
```
- **Beklenen:** `400 Bad Request` + Validation hatası

### Test 6: Validation Testi - Title Çok Uzun
- **Endpoint:** `POST /api/tasks`
- **Request Body:**
```json
{
  "title": "Bu title 200 karakterden fazla olmalı. Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat."
}
```
- **Beklenen:** `400 Bad Request` + "Title cannot exceed 200 characters"

## 📋 Önerilen Test Sırası

1. ✅ **GET /api/tasks** - Boş liste görmek için
2. ➕ **POST /api/tasks** - İlk task'ı oluşturun (Test 3 veya 4)
3. ✅ **GET /api/tasks/{id}** - Oluşturduğunuz task'ı kontrol edin (id=1)
4. ✅ **GET /api/tasks** - Listede göründüğünü doğrulayın
5. ❌ **POST /api/tasks** - Validation testi yapın (Test 5)
6. ✅ **GET /api/tasks/999** - 404 hatasını test edin

## 💡 İpuçları

- Swagger UI'da "Example Value" butonuna tıklayarak örnek JSON görebilirsiniz
- Response'daki `id` değerini not edin, sonraki testlerde kullanacaksınız
- Status code'ları her zaman kontrol edin
- Response body'yi inceleyin, beklediğiniz veriler var mı?

## 🔍 Kontrol Listesi

Test yaparken şunları kontrol edin:

- [ ] Status code doğru mu? (200, 201, 400, 404)
- [ ] Response body formatı doğru mu? (JSON)
- [ ] Gerekli alanlar response'da var mı?
- [ ] Validation hataları anlaşılır mı?
- [ ] POST sonrası Location header var mı? (201 Created için)

