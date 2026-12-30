# ArticleList

C# ve ASP.NET Core öğrenmek için geliştirdiğim, okuduğum makaleleri takip edebileceğim küçük bir web API.

- Makale ekleme, güncelleme, silme ve okunma durumu (`ToRead`, `Reading`, `Finished`)
- Etiket ve not ekleme
- Etikete, duruma ve başlığa göre filtreleme
- BibTeX çıktısı
- PDF yükleme ve indirme

**Teknoloji:** .NET 10, ASP.NET Core (controller), EF Core, SQLite, Swagger UI

**Yapı:** `Controller -> ArticleService -> AppDbContext`

## Çalıştırma

Gerekenler: [.NET 10 SDK](https://dotnet.microsoft.com/download) ve EF Core aracı:

```
dotnet tool install --global dotnet-ef --version "10.0.*"
```

Repo klasöründe:

```
cd ArticleList
dotnet restore
dotnet ef database update
dotnet run
```

Swagger UI: http://localhost:5197/swagger

## Endpoint'ler

| Metot | Adres | Açıklama |
|---|---|---|
| GET | `/articles` | Listeler. İsteğe bağlı filtreler: `tag`, `status`, `search` |
| GET | `/articles/{id}` | Tek makale |
| POST | `/articles` | Makale ekler |
| PUT | `/articles/{id}` | Makaleyi günceller |
| DELETE | `/articles/{id}` | Makaleyi, notlarını ve PDF'ini siler |
| PUT | `/articles/{id}/status?status=Reading` | Okunma durumunu değiştirir |
| POST | `/articles/{id}/tags` | Etiket ekler |
| DELETE | `/articles/{id}/tags/{tagId}` | Etiketi makaleden çıkarır |
| GET | `/articles/{id}/notes` | Notları listeler |
| POST | `/articles/{id}/notes` | Not ekler |
| DELETE | `/articles/{id}/notes/{noteId}` | Notu siler |
| GET | `/articles/{id}/bibtex` | BibTeX metni |
| POST | `/articles/{id}/pdf` | PDF yükler (en fazla 20 MB) |
| GET | `/articles/{id}/pdf` | PDF'i indirir |

## Örnek istek

```http
POST http://localhost:5197/articles
Content-Type: application/json

{
  "title": "Attention Is All You Need",
  "author": "Vaswani, Ashish and Shazeer, Noam",
  "year": 2017,
  "status": "ToRead"
}
```

Cevap (`201 Created`):

```json
{
  "id": 1,
  "title": "Attention Is All You Need",
  "author": "Vaswani, Ashish and Shazeer, Noam",
  "year": 2017,
  "url": null,
  "abstract": null,
  "status": "ToRead",
  "tags": []
}
```

Filtreleme:

```
GET http://localhost:5197/articles?tag=NLP&status=ToRead&search=attention
```
