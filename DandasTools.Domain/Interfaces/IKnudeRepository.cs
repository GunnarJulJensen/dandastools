using DandasTools.Core.Models;


namespace DandasTools.Core.Interfaces
{
    public interface IKnudeRepository
    {
        Task<DandasKnude?> GetFysiskKnudeByIdAsync(int id);
        Task<DandasKnude?> GetFysiskKnudeByNameAsync(string name);
        Task<List<DandasKnude>> GetFysiskeKnuderAsync();
        Task<int> GetKnudeCount();

        Task  <List<DandasKnude>> KnudeListe(int start, int count );    
        
    }

    
}
