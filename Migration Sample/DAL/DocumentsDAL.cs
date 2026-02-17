using Migration_Sample.DTO;
using System.Collections.Generic;
using System.Linq;

namespace Migration_Sample.DAL
{
    public class DocumentsDAL
    {
        // This simulates data returned from a stored procedure
        private static readonly List<DocumentsDTO> _documents = new()
        {
            new DocumentsDTO
            {
                DocumentId = 1,
                DocumentName = "Holdings_Report_Q1.pdf",
                AssetName = "Equity Fund",
                PortfolioName = "Retirement Portfolio"
            },
            new DocumentsDTO
            {
                DocumentId = 2,
                DocumentName = "Performance_Report_Q2.pdf",
                AssetName = "Debt Fund",
                PortfolioName = "Growth Portfolio"
            }
        };

        // Simulates: EXEC sp_GetAllDocuments
        public List<DocumentsDTO> GetAllDocuments()
        {
            return _documents;
        }

        // Simulates: EXEC sp_GetDocumentById @DocumentId
        public DocumentsDTO GetDocumentById(int documentId)
        {
            return _documents.FirstOrDefault(d => d.DocumentId == documentId);
        }

        public bool DeleteDocument(int documentId)
        {
            var doc = _documents.FirstOrDefault(d => d.DocumentId == documentId);
            if (doc == null) return false;

            _documents.Remove(doc);
            return true;
        }


        public bool UpdateDocument(DocumentsDTO document)
        {
            var existing = _documents.FirstOrDefault(d => d.DocumentId == document.DocumentId);
            if (existing == null) return false;

            existing.DocumentName = document.DocumentName;
            existing.AssetName = document.AssetName;
            existing.PortfolioName = document.PortfolioName;
            return true;
        }

    }
}
