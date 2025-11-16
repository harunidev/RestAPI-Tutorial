# Swagger Test Örnekleri

Bu dokümanda Swagger UI kullanarak API'yi test etmek için örnek senaryolar bulunmaktadır.

## Swagger UI'ya Erişim

1. Uygulamayı başlatın: `dotnet run`
2. Tarayıcıda şu adrese gidin: `https://localhost:7269/swagger` veya `http://localhost:5062/swagger`

## GET Testleri

### 1. Tüm Task'ları Getir (GET /api/tasks)

**Adımlar:**
1. Swagger UI'da `GET /api/tasks` endpoint'ini bulun
2. "Try it out" butonuna tıklayın
3. "Execute" butonuna tıklayın

**Beklenen Sonuç:**
- **Status Code:** `200 OK`
- **Response Body:** Task listesi (başlangıçta boş array olabilir)

**Örnek Response:**
```json
[
  {
    "id": 1,
    "title": "Örnek Task",
    "description": "Bu bir örnek task açıklamasıdır",
    "isCompleted": false,
    "dueDate": "2024-12-31T23:59:59Z",
    "createdAt": "2024-11-17T10:00:00Z",
    "updatedAt": "2024-11-17T10:00:00Z"
  }
]
```

### 2. ID ile Task Getir (GET /api/tasks/{id})

**Adımlar:**
1. Swagger UI'da `GET /api/tasks/{id}` endpoint'ini bulun
2. "Try it out" butonuna tıklayın
3. `id` parametresine `1` girin
4. "Execute" butonuna tıklayın

**Test Senaryoları:**

#### Senaryo 1: Geçerli ID
- **id:** `1`
- **Beklenen:** `200 OK` - Task detayları

#### Senaryo 2: Geçersiz ID (Task yok)
- **id:** `999`
- **Beklenen:** `404 Not Found`
- **Response:**
```json
{
  "message": "Task with ID 999 was not found."
}
```

#### Senaryo 3: Geçersiz ID Formatı
- **id:** `abc`
- **Beklenen:** `400 Bad Request` (otomatik validation)

## POST Testleri

### 1. Yeni Task Oluştur (POST /api/tasks)

#### Test 1: Minimum Gerekli Alanlarla Task Oluştur

**Adımlar:**
1. Swagger UI'da `POST /api/tasks` endpoint'ini bulun
2. "Try it out" butonuna tıklayın
3. Request body'ye aşağıdaki JSON'ı yapıştırın:

```json
{
  "title": "İlk Task'ım"
}
```

4. "Execute" butonuna tıklayın

**Beklenen Sonuç:**
- **Status Code:** `201 Created`
- **Response Body:** Oluşturulan task
- **Location Header:** `/api/tasks/1` (oluşturulan task'ın URL'i)

**Örnek Response:**
```json
{
  "id": 1,
  "title": "İlk Task'ım",
  "description": null,
  "isCompleted": false,
  "dueDate": null,
  "createdAt": "2024-11-17T10:00:00Z",
  "updatedAt": "2024-11-17T10:00:00Z"
}
```

#### Test 2: Tüm Alanlarla Task Oluştur

**Request Body:**
```json
{
  "title": "Önemli Toplantı",
  "description": "Müşteri ile yapılacak önemli bir toplantı. Sunum hazırlığı yapılmalı.",
  "dueDate": "2024-12-15T14:00:00Z"
}
```

**Beklenen Sonuç:**
- **Status Code:** `201 Created`
- **Response:** Tüm alanlar dolu task objesi

#### Test 3: Geçersiz Veri ile Task Oluştur (Validation Testi)

**Test 3a: Title Eksik**
```json
{
  "description": "Sadece açıklama var, title yok"
}
```

**Beklenen:**
- **Status Code:** `400 Bad Request`
- **Response:**
```json
{
  "errors": {
    "Title": ["Title is required"]
  }
}
```

**Test 3b: Title Çok Uzun (200 karakterden fazla)**
```json
{
  "title": "Bu çok uzun bir title örneği. 200 karakterden fazla olmalı. Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris."
}
```

**Beklenen:**
- **Status Code:** `400 Bad Request`
- **Response:**
```json
{
  "errors": {
    "Title": ["Title cannot exceed 200 characters"]
  }
}
```

**Test 3c: Description Çok Uzun (1000 karakterden fazla)**
```json
{
  "title": "Geçerli Title",
  "description": "Bu açıklama 1000 karakterden fazla olmalı. Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum. Sed ut perspiciatis unde omnis iste natus error sit voluptatem accusantium doloremque laudantium, totam rem aperiam, eaque ipsa quae ab illo inventore veritatis et quasi architecto beatae vitae dicta sunt explicabo. Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt. Neque porro quisquam est, qui dolorem ipsum quia dolor sit amet, consectetur, adipisci velit, sed quia non numquam eius modi tempora incidunt ut labore et dolore magnam aliquam quaerat voluptatem. Ut enim ad minima veniam, quis nostrum exercitationem ullam corporis suscipit laboriosam, nisi ut aliquid ex ea commodi consequatur? Quis autem vel eum iure reprehenderit qui in ea voluptate velit esse quam nihil molestiae consequatur, vel illum qui dolorem eum fugiat quo voluptas nulla pariatur?"
}
```

**Beklenen:**
- **Status Code:** `400 Bad Request`
- **Response:**
```json
{
  "errors": {
    "Description": ["Description cannot exceed 1000 characters"]
  }
}
```

## Test Senaryosu: Tam Akış

Aşağıdaki adımları sırayla takip ederek tam bir test akışı gerçekleştirebilirsiniz:

### Adım 1: İlk Task'ı Oluştur
```json
{
  "title": "Swagger Test Task",
  "description": "Bu task Swagger testi için oluşturuldu",
  "dueDate": "2024-12-31T23:59:59Z"
}
```
**Not:** Response'dan dönen `id` değerini not edin (örneğin: `1`)

### Adım 2: Oluşturulan Task'ı Getir
- `GET /api/tasks/1` endpoint'ini kullanın
- Oluşturduğunuz task'ın döndüğünü doğrulayın

### Adım 3: Tüm Task'ları Listele
- `GET /api/tasks` endpoint'ini kullanın
- Oluşturduğunuz task'ın listede göründüğünü doğrulayın

### Adım 4: Task'ı Güncelle (PUT)
```json
{
  "title": "Güncellenmiş Swagger Test Task",
  "isCompleted": true
}
```

### Adım 5: Güncellenmiş Task'ı Kontrol Et
- `GET /api/tasks/1` ile güncellemelerin yansıdığını doğrulayın

### Adım 6: Task'ı Sil
- `DELETE /api/tasks/1` endpoint'ini kullanın
- `204 No Content` döndüğünü doğrulayın

### Adım 7: Silinen Task'ı Tekrar Getirmeyi Dene
- `GET /api/tasks/1` endpoint'ini kullanın
- `404 Not Found` döndüğünü doğrulayın

## Swagger UI İpuçları

1. **Request Body Düzenleme:**
   - Swagger UI'da request body alanına tıklayın
   - Örnek JSON'ı düzenleyebilirsiniz
   - "Example Value" butonuna tıklayarak örnek değerleri görebilirsiniz

2. **Response İnceleme:**
   - "Execute" sonrası response'u inceleyin
   - Status code'u kontrol edin
   - Response body'yi JSON formatında görüntüleyin
   - Response headers'ı inceleyin (özellikle POST için Location header)

3. **Hata Durumları:**
   - Validation hatalarını test edin
   - 404 durumlarını test edin
   - Response'daki hata mesajlarını okuyun

4. **Çoklu Test:**
   - Birden fazla task oluşturup listeyi test edin
   - Farklı kombinasyonlar deneyin

## Örnek Test Verileri

### Senaryo 1: Günlük Task'lar
```json
{
  "title": "Kahvaltı yap",
  "description": "Sağlıklı bir kahvaltı hazırla",
  "dueDate": "2024-11-18T08:00:00Z"
}
```

### Senaryo 2: İş Task'ı
```json
{
  "title": "Proje sunumu hazırla",
  "description": "Müşteri sunumu için PowerPoint hazırlığı",
  "dueDate": "2024-11-20T10:00:00Z"
}
```

### Senaryo 3: Kişisel Task
```json
{
  "title": "Spor yap",
  "description": "1 saat koşu veya fitness",
  "dueDate": "2024-11-17T18:00:00Z"
}
```

## Troubleshooting

**Problem:** Swagger UI açılmıyor
- **Çözüm:** Uygulamanın çalıştığından emin olun ve doğru portu kullanın

**Problem:** 404 hatası alıyorum
- **Çözüm:** Endpoint URL'lerini kontrol edin (`/api/tasks`)

**Problem:** Validation hataları görmüyorum
- **Çözüm:** Request body'de gerekli alanları boş bırakın veya geçersiz değerler girin

**Problem:** CORS hatası
- **Çözüm:** Bu basit API'de CORS yapılandırması yok, ancak gerekirse `Program.cs`'e eklenebilir

