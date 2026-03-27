using System;

namespace GeradorDocumentosInterativo.Interfaces
{
    public interface IDocumento
    {
        void Gerar(string conteudo);
        void Salvar(string nomeArquivo);
    }
}
