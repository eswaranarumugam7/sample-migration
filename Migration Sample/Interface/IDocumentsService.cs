using Migration_Sample.DTO;

namespace Migration_Sample.Interface
{
    public interface IDocumentsService
    {
        List<DocumentsDTO> GetAllDocuments();
        DocumentsDTO GetDocumentById(int documentId);
        bool DeleteDocument(int documentId);
        bool UpdateDocument(DocumentsDTO document);


    }
}
