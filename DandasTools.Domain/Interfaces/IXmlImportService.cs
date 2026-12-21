namespace DandasTools.Core.Interfaces
{
    public interface IXmlImportService
    {
        Task<XmlImportResult> ImportAsync(
            Stream xmlStream,
            string databasePath,
            CancellationToken cancellationToken);
    }

    public sealed record XmlImportResult(bool IsSuccess, string Message);
}
