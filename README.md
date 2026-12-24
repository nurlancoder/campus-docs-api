# CampusDocs API

A small ASP.NET Core 8 Web API for managing students and their documents, built as a secure-programming exercise. It focuses on input validation and safe file uploads rather than a database — the data is kept in memory.

## Endpoints

**Students** (`/api/students`)

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/students` | List all students |
| GET | `/api/students/{id}` | Get one student |
| POST | `/api/students` | Create a student |
| PUT | `/api/students/{id}` | Update a student |
| DELETE | `/api/students/{id}` | Delete a student |

**Documents** (`/api/documents`)

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/documents` | List all documents |
| GET | `/api/documents/{id}` | Get one document |
| GET | `/api/documents/owner/{ownerId}` | Documents of one student |
| POST | `/api/documents` | Create a document record |
| POST | `/api/documents/upload` | Upload a file |
| DELETE | `/api/documents/{id}` | Delete a document |

## Security notes

- Request bodies are validated with **FluentValidation** before any processing.
- File uploads are limited to **5 MB** and only `.pdf` and `.docx` are accepted.
- The real file type is checked against its magic bytes, not just the extension, so a renamed file is rejected.
- Uploaded files are stored under a new random GUID name, so the user's original file name can't be used for path tricks.

## Run it

```bash
cd src/CampusDocs.Api
dotnet run
```

Then open the Swagger UI that the console prints (for example `https://localhost:7010/swagger`).

## Tech

ASP.NET Core 8 · FluentValidation · Swagger / OpenAPI
