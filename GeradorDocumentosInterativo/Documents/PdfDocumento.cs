using System;
using System.IO;
using GeradorDocumentosInterativo.Interfaces;

namespace GeradorDocumentosInterativo.Documents
{
    public class PdfDocumento : IDocumento
    {
        private const string OutputPath = "Output";

        private string _conteudo;

        public void Gerar(string conteudo)
        {
            _conteudo = conteudo;
            Console.WriteLine($@"[PDF] Gerando conteúdo para documento PDF: 
{conteudo}");
        }

        public void Salvar(string nomeArquivo)
        {
            string directoryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, OutputPath);
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
            string filePath = Path.Combine(directoryPath, $"{nomeArquivo}.pdf");

            // Simulação de PDF: escreve um arquivo de texto com extensão .pdf
            // Para geração real de PDF, uma biblioteca externa seria necessária (ex: iTextSharp, PdfSharp)
            string simulatedContent = $@"--- Conteúdo Simulado de PDF ---

{nomeArquivo}

{DateTime.Now}

{_conteudo}

--- Fim do Conteúdo Simulado ---

(Este é um arquivo de texto com extensão .pdf para demonstração. Para PDF real, use uma biblioteca específica.)";

            File.WriteAllText(filePath, simulatedContent);
            Console.WriteLine($"[PDF] Arquivo PDF simulado salvo em: {filePath}");
        }
    }
}
