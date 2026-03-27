using GeradorDocumentosInterativo.Interfaces;
using GeradorDocumentosInterativo.Documents;

namespace GeradorDocumentosInterativo.Factories
{
    public class TextDocumentoFactory : IDocumentoFactory
    {
        public IDocumento CriarDocumento()
        {
            return new TextDocumento();
        }
    }
}
