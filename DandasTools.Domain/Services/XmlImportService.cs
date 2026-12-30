using DandasTools.Core.Interfaces;
using System.Xml;
using DandasTools.Core.enums;

namespace DandasTools.Core.Services
{
    public sealed class XmlImportService : IXmlImportService
    {
        private readonly IKnudeRepository _knudeRepository;

        public XmlImportService(IKnudeRepository knudeRepository)
        {
            _knudeRepository = knudeRepository;
        }

        public async Task<XmlImportResult> IsValidAsync(
            Stream xmlStream,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(xmlStream);

            cancellationToken.ThrowIfCancellationRequested();

            var settings = new XmlReaderSettings
            {
                Async = true,
                IgnoreWhitespace = true,
                IgnoreComments = true,
                DtdProcessing = DtdProcessing.Prohibit
            };
            
            try
            {
                using XmlReader reader = XmlReader.Create(xmlStream, settings);

                while (await reader.ReadAsync())
                {
                    cancellationToken.ThrowIfCancellationRequested();
                }

                return new XmlImportResult(true, "XML-filen er gyldig.");
            }
            catch (XmlException)
            {
                return new XmlImportResult(false, "XML-filen er ugyldig.");
            }
        }

        public async Task<XmlImportResult> ImportAsync(
            Stream xmlStream,
            string databasePath,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(xmlStream);

            if (string.IsNullOrWhiteSpace(databasePath))
            {
                return new XmlImportResult(
                    false,
                    "Der er ikke valgt et aktivt Dandas-projekt.");
            }

            cancellationToken.ThrowIfCancellationRequested();
            int antal = await _knudeRepository.GetKnudeCount();
            var settings = new XmlReaderSettings
            {
                Async = true,
                IgnoreWhitespace = true,
                IgnoreComments = true,
                DtdProcessing = DtdProcessing.Prohibit
            };

            try
            {
                using XmlReader reader = XmlReader.Create(xmlStream, settings);
                var elementCount = 0;

                while (await reader.ReadAsync())
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    if (reader.NodeType == XmlNodeType.Element)
                    {
                        elementCount++;
                    }
                }

                return new XmlImportResult(
                    false,
                    $"XML-filen er læst streaming (antal elementer: {elementCount}).     Importlogikken er endnu ikke implementeret.");
            }
            catch (XmlException exception)
            {
                return new XmlImportResult(
                    false,
                    $"XML-filen er ugyldig: {exception.Message}");
            }
        }





        public async Task<(DandasGroup Group, DandasVersion Version)> GetMetaAsync(string filePath)
        {
            var settings = new XmlReaderSettings
            {
                IgnoreWhitespace = true,
                IgnoreComments = true
            };
            using XmlReader reader = XmlReader.Create(filePath, settings);

            // MoveToContent() springer XML-deklarationer, kommentarer og whitespace over
            // og stopper ved det første egentlige indhold (rodelementet).
            if (reader.MoveToContent() == XmlNodeType.Element)
            {
                string name = reader.Name;
                var attributes = new Dictionary<string, string>();

                if (reader.HasAttributes)
                {
                    while (reader.MoveToNextAttribute())
                    {
                        attributes[reader.Name] = reader.Value;
                    }
                    // God praksis at flytte tilbage til elementet, hvis readeren skal bruges videre
                    reader.MoveToElement();
                }

                DandasGroupExtensions.TryParseXmlName(name, out var group);
                if (group != DandasGroup.None)
                {
                    var xmlns = attributes.GetValueOrDefault("xmlns") ?? string.Empty;
                    DandasVersionExtensions.TryParseXmlName(xmlns, out var version);

                    if (version != DandasVersion.None)
                    {
                        return (group, version);
                    }
                }

                return (DandasGroup.None, DandasVersion.None); // Returnerer null, hvis filen er tom eller ikke indeholder et element
            }

            return (DandasGroup.None, DandasVersion.None); // Returnerer null, hvis filen er tom eller ikke indeholder et element
        }

        public async Task<XmlImportResult> Prerequisite(
            DandasGroup dandasGroup,
            CancellationToken cancellationToken)
        {

            cancellationToken.ThrowIfCancellationRequested();

            switch (dandasGroup)
            {
                case DandasGroup.KnudeGroup:
                    return new XmlImportResult(true, "");

                case DandasGroup.LedningGroup:
                    return (await _knudeRepository.GetKnudeCount() == 0)
                        ? new XmlImportResult(false, "Der er ingen knuder i databasen. Import af ledninger kan derfor ikke foretages.")
                        : new XmlImportResult(true, "");

                default:
                    return new XmlImportResult(false, "Der er ikke valgt et aktivt Dandas-projekt.");
            }



        }
    }
}
