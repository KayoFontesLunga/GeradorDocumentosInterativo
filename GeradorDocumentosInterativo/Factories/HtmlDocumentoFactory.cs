using GeradorDocumentosInterativo.Interfaces;
using GeradorDocumentosInterativo.Documents;

namespace GeradorDocumentosInterativo.Factories
{
    public class HtmlDocumentoFactory : IDocumentoFactory
    {
        public IDocumento CriarDocumento()
        {
            return new HtmlDocumento();
        }
    }
}
