using DandasTools.Core.Interfaces;

namespace DandasTools.Core.Services
{
    public sealed class XmlImportService : IXmlImportService
    {
        public Task<XmlImportResult> ImportAsync(
            Stream xmlStream,
            string databasePath,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(xmlStream);

            if (string.IsNullOrWhiteSpace(databasePath))
            {
                return Task.FromResult(new XmlImportResult(
                    false,
                    "Der er ikke valgt et aktivt Dandas-projekt."));
            }

            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(new XmlImportResult(
                false,
                "XML-import er endnu ikke implementeret."));
        }
    }
}
