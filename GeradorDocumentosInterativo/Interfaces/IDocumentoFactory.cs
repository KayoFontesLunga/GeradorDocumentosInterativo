using GeradorDocumentosInterativo.Interfaces;

namespace GeradorDocumentosInterativo.Interfaces
{
    public interface IDocumentoFactory
    {
        IDocumento CriarDocumento();
    }
}
