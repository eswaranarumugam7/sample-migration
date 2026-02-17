using Migration_Sample.DTO;
using Migration_Sample.Interface;
using Migration_Sample.DAL;
using System.Collections.Generic;


namespace Migration_Sample.Services
{
    public class DocumentsService : IDocumentsService
    {
        private readonly DocumentsDAL _documentsDal;

        public DocumentsService()
        {
            // In real project this would be injected
            _documentsDal = new DocumentsDAL();
        }

        public List<DocumentsDTO> GetAllDocuments()
        {
            return _documentsDal.GetAllDocuments();
        }

        public DocumentsDTO GetDocumentById(int documentId)
        {
            return _documentsDal.GetDocumentById(documentId);
        }

        public bool DeleteDocument(int documentId)
        {
            return _documentsDal.DeleteDocument(documentId);
        }


        public bool UpdateDocument(DocumentsDTO document)
        {
            return _documentsDal.UpdateDocument(document);
        }

    }
}
