using CampusDocs.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata;


namespace CampusDocs.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
    {
        private const long MaxFileSize = 5 * 1024 * 1024;

        private static readonly Dictionary<string, byte[]> AllowedExtensions =
            new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase)
            {
                { ".pdf", new byte[] { 0x25, 0x50, 0x44, 0x46 } },
                { ".docx", new byte[] { 0x50, 0x4B, 0x03, 0x04 } }
            };

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(SourceDocuments);
        }

        [HttpGet("{id}")]
        public IActionResult GetDocumentById(int id)
        {
            Documents? doc = SourceDocuments.FirstOrDefault(w => w.Id == id);
            if (doc is null)
                return NotFound();

            return Ok(doc);

        }

        [HttpPost]
        public IActionResult CreateDocument(Documents doc)
        {
            doc.Id = SourceDocuments.Max(x => x.Id) + 1;
            doc.CreatedAt = DateTime.UtcNow;



            SourceDocuments.Add(doc);
            return CreatedAtAction(nameof(GetDocumentById), new { id = doc.Id }, doc);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteDocument(int id)
        {

            var doc = SourceDocuments.FirstOrDefault(f => f.Id == id);
            if (doc is null)
                return NotFound();

            SourceDocuments.Remove(doc);

            return NoContent();
        }

        [HttpGet("owner/{ownerId}")]
        public IActionResult GetDocumentsByOwnerId(int ownerId)
        {
            var doc = SourceDocuments.Where(w => w.OwnerId == ownerId).ToList();

            if (doc is null)
                return NotFound();

            return Ok(doc);

        }

        [HttpPost("upload")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Fayl boş ola bilməz.");

            if (file.Length > MaxFileSize)
                return BadRequest("Faylın ölçüsü 5 MB-dan çox ola bilməz.");

            var extension = Path.GetExtension(file.FileName);
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.ContainsKey(extension))
                return BadRequest("Yalnız .pdf və .docx faylları qəbul edilir.");

            var signature = AllowedExtensions[extension];
            var header = new byte[signature.Length];
            using (var stream = file.OpenReadStream())
            {
                var read = await stream.ReadAsync(header, 0, header.Length);
                if (read < signature.Length || !CheckSignature(header, signature))
                    return BadRequest("Faylın məzmunu extension ilə uyğun gəlmir.");
            }

            var safeFileName = Guid.NewGuid().ToString() + extension.ToLower();
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
            Directory.CreateDirectory(uploadsFolder);

            var fullPath = Path.Combine(uploadsFolder, safeFileName);
            using (var target = new FileStream(fullPath, FileMode.CreateNew))
            {
                await file.CopyToAsync(target);
            }

            return Ok(new
            {
                Message = "Fayl uğurla yükləndi.",
                StoredFileName = safeFileName,
                Size = file.Length
            });
        }

        private bool CheckSignature(byte[] header, byte[] signature)
        {
            for (int i = 0; i < signature.Length; i++)
            {
                if (header[i] != signature[i])
                    return false;
            }
            return true;
        }





        private static readonly List<Documents> SourceDocuments =
[
    new Documents
    {
        Id = 1,
        Title = "Secure Programming - Lecture 1",
        Content = "Introduction to secure programming and Secure SDLC.",
        OwnerId = 1,
        CreatedAt = DateTime.UtcNow
    },
    new Documents
    {
        Id = 2,
        Title = "Database Security Notes",
        Content = "Introduction to database security concepts.",
        OwnerId = 1,
        CreatedAt = DateTime.UtcNow
    },
    new Documents
    {
        Id = 3,
        Title = "System Programming Notes",
        Content = "Linux, kernel and system call introduction.",
        OwnerId = 2,
        CreatedAt = DateTime.UtcNow
    },
    new Documents
    {
        Id = 4,
        Title = "Project Requirements",
        Content = "Initial requirements for the CampusDocs project.",
        OwnerId = 2,
        CreatedAt = DateTime.UtcNow
    },
    new Documents
    {
        Id = 5,
        Title = "Meeting Notes",
        Content = "Notes from the weekly project meeting.",
        OwnerId = 3,
        CreatedAt = DateTime.UtcNow
    }
];
    }
}
