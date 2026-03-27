using System;
using System.Collections.Generic;
using GeradorDocumentosInterativo.Interfaces;
using GeradorDocumentosInterativo.Factories;

namespace GeradorDocumentosInterativo.Providers
{
    public class DocumentFactoryProvider
    {
        private readonly Dictionary<string, IDocumentoFactory> _factories;

        public DocumentFactoryProvider()
        {
            _factories = new Dictionary<string, IDocumentoFactory>(StringComparer.OrdinalIgnoreCase);
            // Registra as fábricas disponíveis. Novas fábricas podem ser adicionadas aqui.
            _factories.Add("PDF", new PdfDocumentoFactory());
            _factories.Add("HTML", new HtmlDocumentoFactory());
            _factories.Add("TXT", new TextDocumentoFactory());
        }

        public IDocumentoFactory GetFactory(string tipoDocumento)
        {
            if (_factories.TryGetValue(tipoDocumento, out var factory))
            {
                return factory;
            }
            throw new ArgumentException($"Tipo de documento '{tipoDocumento}' não suportado.");
        }

        public IEnumerable<string> GetAvailableDocumentTypes()
        {
            return _factories.Keys;
        }
    }
}
