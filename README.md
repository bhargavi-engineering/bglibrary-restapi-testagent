# BGBookLbrary

A RESTful API for managing library books and reading history, built with ASP.NET Core and Entity Framework Core backed by SQL Server.

![Version](https://img.shields.io/badge/version-1.0.0-blue)
![.NET](https://img.shields.io/badge/.NET-8.0-purple)

---

## Features

- Browse and paginate the library book catalogue
- Books organized by genre via a many-to-many relationship
- HATEOAS-style responses with navigation links (`LinkDTO`)
- Database seeding endpoint for local development
- Global error handling middleware
- Pagination support on all list endpoints

---

## Tech stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core |
| ORM | Entity Framework Core |
| Database | SQL Server |
| API Spec | OpenAPI 3.0 / Swagger |
| Auth | Coming soon |

---

## Getting started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (local or Docker)
- [EF Core CLI tools](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)
  ```bash
  dotnet tool install --global dotnet-ef
  ```

### Installation

```bash
# Clone the repo
git clone https://github.com/bhargavi-engineering/bglibrary-restapi-testagent.git
cd BGBookLbrary

# Restore dependencies
dotnet restore
```

### Configuration

Update `appsettings.Development.json` with your SQL Server connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MyLibraryDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Database setup

```bash
# Apply migrations
dotnet ef database update

# Start the API
dotnet run
```

### Seed the database

Once the API is running, seed it with initial book data:

```
PUT http://localhost:40443/Seed
```

Or use Swagger UI at `http://localhost:40443/swagger`.

---

## API endpoints

### Books

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/Books` | Returns a paginated list of books |

#### GET /Books

Returns a paginated catalogue of books with HATEOAS navigation links.

**Query parameters**

| Parameter | Type | Default | Description |
|---|---|---|---|
| `pageIndex` | integer | `0` | Zero-based page index |
| `pageSize` | integer | `10` | Number of records per page |

**Example request**
```
GET /Books?pageIndex=0&pageSize=10
```

**Example response**
```json
{
  "links": [
    { "href": "/Books?pageIndex=1&pageSize=10", "rel": "next", "type": "GET" }
  ],
  "pageIndex": 0,
  "pageSize": 10,
  "recordCount": 150,
  "data": [
    {
      "id": 1,
      "title": "The Great Gatsby",
      "publisher": "Scribner",
      "authors": "F. Scott Fitzgerald",
      "languageCode": "en",
      "isbn": "0743273567",
      "isbN13": "9780743273565",
      "publicationYear": 1925,
      "pageCount": 180,
      "ratingAverage": 3.91,
      "ratingsCount": 4736942,
      "reviewsCount": 87590,
      "createdDate": "2024-01-01T00:00:00Z",
      "lastModifiedDate": "2024-01-01T00:00:00Z",
      "books_Genres": [
        { "bookId": 1, "genreId": 3, "createdDate": "2024-01-01T00:00:00Z" }
      ]
    }
  ]
}
```

---

### Seed

| Method | Endpoint | Description |
|---|---|---|
| `PUT` | `/Seed` | Seeds the database with initial book and genre data |

---

### Error handling

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/error` | Global error handler (used internally by middleware) |
| `GET` | `/error/test` | Triggers a test exception to verify error handling |

---

## Data models

### Book

| Field | Type | Constraints |
|---|---|---|
| `id` | integer | Required |
| `title` | string | Required, max 500 chars |
| `publisher` | string | Required, max 200 chars |
| `authors` | string | Required, max 1000 chars |
| `languageCode` | string | Required, max 100 chars |
| `isbn` | string | Required, max 100 chars |
| `isbN13` | string | Required, max 100 chars |
| `publicationYear` | integer | Required |
| `pageCount` | integer | Required |
| `ratingAverage` | double | Required |
| `ratingsCount` | integer | Required |
| `reviewsCount` | integer | Required |
| `createdDate` | datetime | Required |
| `lastModifiedDate` | datetime | Required |
| `books_Genres` | Genre[] | Optional, many-to-many |

### Genre

| Field | Type | Constraints |
|---|---|---|
| `id` | integer | Required |
| `genreName` | string | Required, max 200 chars |
| `createdDate` | datetime | Required |
| `lastModifiedDate` | datetime | Required |

### BookArrayRestDTO (paginated response)

| Field | Type | Description |
|---|---|---|
| `links` | LinkDTO[] | HATEOAS navigation links |
| `pageIndex` | integer | Current page (zero-based) |
| `pageSize` | integer | Records per page |
| `recordCount` | integer | Total records in database |
| `data` | Book[] | Books for current page |

---

## Roadmap

- [ ] Authentication & authorization (JWT)
- [ ] `GET /Books/{id}` — get a single book by ID
- [ ] `POST /Books` — add a new book
- [ ] `PUT /Books/{id}` — update a book
- [ ] `DELETE /Books/{id}` — delete a book
- [ ] Genre endpoints (`GET /Genres`, `GET /Genres/{id}`)
- [ ] Search and filter (by title, author, genre, year)
- [ ] Reading history tracking per user
- [ ] Docker support
- [ ] Automated test suite (coming in next commit via AI Test Agent)

---

## Project structure

```
my-library-api/
├── Controllers/
│   ├── BooksController.cs
│   └── SeedController.cs
├── Data/
│   └── books_dataset.csv
├── Models/
│   ├── Book.cs
│   ├── Genre.cs
│   └── Books_Genres.cs
│   └── ApplicationDbCotext.cs
├── DTO/
│   ├── RestDTO.cs
│   └── LinkDTO.cs
├── Migrations/
├── appsettings.json
│  └── appsettings.Development.json
│  └── appsettings.Staging.json
├── Program.cs
└── README.md
```

---

## Contributing

Pull requests are welcome. For major changes please open an issue first.

1. Fork the repo
2. Create a feature branch: `git checkout -b feature/my-feature`
3. Commit your changes: `git commit -m 'Add my feature'`
4. Push: `git push origin feature/my-feature`
5. Open a pull request

---
