using Microsoft.AspNetCore.Mvc;
using Migration_Sample.Interface;
using Migration_Sample.DTO;


namespace Migration_Sample.Controllers
{
    [ApiController]
    [Route("api/documents")]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentsService _documentsService;

        public DocumentsController(IDocumentsService documentsService)
        {
            _documentsService = documentsService;
        }

        // GET: api/documents
        [HttpGet]
        public IActionResult GetAllDocuments()
        {
            var documents = _documentsService.GetAllDocuments();
            return Ok(documents);
        }

        // GET: api/documents/1
        [HttpGet("{id}")]
        public IActionResult GetDocumentById(int id)
        {
            var document = _documentsService.GetDocumentById(id);

            if (document == null)
                return NotFound();

            return Ok(document);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteDocument(int id)
        {
            var result = _documentsService.DeleteDocument(id);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpPut]
        public IActionResult UpdateDocument([FromBody] DocumentsDTO document)
        {
            var result = _documentsService.UpdateDocument(document);

            if (!result)
                return NotFound();

            return Ok();
        }

    }
}
