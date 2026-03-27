using System;
using System.Collections.Generic;
using GeradorDocumentosInterativo.Interfaces;
using GeradorDocumentosInterativo.Providers;

namespace GeradorDocumentosInterativo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Gerador de Documentos Interativo (SOLID + Factory Method) ===\n");

            var factoryProvider = new DocumentFactoryProvider();

            while (true)
            {
                Console.WriteLine("\nEscolha o tipo de documento para gerar:");
                Console.WriteLine($"Opções: {string.Join(", ", factoryProvider.GetAvailableDocumentTypes())}");
                Console.WriteLine("Digite 'sair' para encerrar.");
                Console.Write("Tipo de documento: ");
                string tipoDocumento = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(tipoDocumento) || tipoDocumento.ToLower() == "sair")
                {
                    break;
                }

                try
                {
                    IDocumentoFactory fabrica = factoryProvider.GetFactory(tipoDocumento);

                    Console.Write("Digite o conteúdo do documento: ");
                    string conteudo = Console.ReadLine();

                    Console.Write("Digite o nome do arquivo (sem extensão): ");
                    string nomeArquivo = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(nomeArquivo))
                    {
                        Console.WriteLine("Nome do arquivo não pode ser vazio. Tente novamente.");
                        continue;
                    }

                    IDocumento documento = fabrica.CriarDocumento();
                    documento.Gerar(conteudo);
                    documento.Salvar(nomeArquivo);

                    Console.WriteLine("\nDocumento gerado e salvo com sucesso!");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Erro: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ocorreu um erro inesperado: {ex.Message}");
                }
                Console.WriteLine("--------------------------------------------------");
            }

            Console.WriteLine("\nPrograma encerrado. Pressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}
