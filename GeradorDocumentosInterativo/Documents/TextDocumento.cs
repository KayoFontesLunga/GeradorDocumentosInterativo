using System;
using System.IO;
using GeradorDocumentosInterativo.Interfaces;

namespace GeradorDocumentosInterativo.Documents
{
    public class TextDocumento : IDocumento
    {
        private const string OutputPath = "Output";

        private string _conteudo;

        public void Gerar(string conteudo)
        {
            _conteudo = conteudo;
            Console.WriteLine($"[TXT] Gerando conteúdo para documento de Texto Simples: \n{conteudo}");
        }

        public void Salvar(string nomeArquivo)
        {
            string directoryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, OutputPath);
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
            string filePath = Path.Combine(directoryPath, $"{nomeArquivo}.txt");

            File.WriteAllText(filePath, _conteudo);
            Console.WriteLine($"[TXT] Arquivo de Texto Simples salvo em: {filePath}");
        }
    }
}
