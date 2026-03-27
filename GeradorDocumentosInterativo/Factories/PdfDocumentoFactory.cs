using GeradorDocumentosInterativo.Interfaces;
using GeradorDocumentosInterativo.Documents;

namespace GeradorDocumentosInterativo.Factories
{
    public class PdfDocumentoFactory : IDocumentoFactory
    {
        public IDocumento CriarDocumento()
        {
            return new PdfDocumento();
        }
    }
}
