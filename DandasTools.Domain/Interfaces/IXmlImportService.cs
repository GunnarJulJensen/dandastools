using DandasTools.Core.enums;
namespace DandasTools.Core.Interfaces
{
    public interface IXmlImportService
    {
        Task<XmlImportResult> ImportAsync(
            Stream xmlStream,
            string databasePath,
            CancellationToken cancellationToken);

        Task<XmlImportResult> IsValidAsync(
            Stream xmlStream,
            CancellationToken cancellationToken);

        Task<(DandasGroup Group, DandasVersion Version)> GetMetaAsync(string filePath);
        
        Task<XmlImportResult> Prerequisite(
            DandasGroup dandasGroup,
            CancellationToken cancellationToken);

    }



    public sealed record XmlImportResult(bool IsSuccess, string Message);
}
