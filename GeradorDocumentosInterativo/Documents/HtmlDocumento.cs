using System;
using System.IO;
using GeradorDocumentosInterativo.Interfaces;

namespace GeradorDocumentosInterativo.Documents
{
    public class HtmlDocumento : IDocumento
    {
        private const string OutputPath = "Output";

        private string _conteudo;

        public void Gerar(string conteudo)
        {
            _conteudo = conteudo;
            Console.WriteLine($@"[HTML] Gerando conteúdo para documento HTML: 
{conteudo}");
        }

        public void Salvar(string nomeArquivo)
        {
            string directoryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, OutputPath);
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
            string filePath = Path.Combine(directoryPath, $"{nomeArquivo}.html");

            string htmlContent = $@"<!DOCTYPE html>
<html>
<head><title>{nomeArquivo}</title></head>
<body>
<h1>{nomeArquivo}</h1>
<p>{_conteudo}</p>
</body>
</html>";

            File.WriteAllText(filePath, htmlContent);
            Console.WriteLine($"[HTML] Arquivo HTML salvo em: {filePath}");
        }
    }
}
