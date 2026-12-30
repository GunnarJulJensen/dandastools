using DandasTools.Core.Models;


using System.IO;
using System;
using System.Threading.Tasks;
using DandasTools.Core.Interfaces;

namespace DandasTools.Core.Services
{
    public class KnudeService
    {
        private readonly string _connectionString;
        private readonly IKnudeRepository _knudeRepository;
        
        public KnudeService(IKnudeRepository knudeRepository)
        {
            _connectionString = string.Empty;
            
            _knudeRepository = knudeRepository;
        }


        //public DandasService(string fileName)
        //{
        //    _connectionString = fileName;
        //    _db = new DandasDb(fileName);
        //}

        //private string OpenDatabase(string accessFileName)
        //{
        //    if (!File.Exists(accessFileName))
        //    {
        //        throw new FileNotFoundException($"The specified file '{accessFileName}' does not exist.");
        //    }
        //    var ext = Path.GetExtension(accessFileName).ToLower();
        //    string connectionString = ext.Equals(".accdb", StringComparison.OrdinalIgnoreCase) ?
        //        @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" :
        //        @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=";
        //    connectionString += accessFileName;
        //    return connectionString;
        //}

        //public void CheckModel()
        //{

        //    try
        //    {
        //        var entities = db.Model.GetEntityTypes();
        //        foreach (var entity in entities)
        //        {
        //            // You can add logic here to inspect the entity types if needed
        //        }
        //    }
        //    finally
        //    {
        //        // Call cleanup method if one exists
        //    }
        //}
        public async Task<DandasKnude?> GetKnudeById(int id)
        {
            try
            {
                var knude = await _knudeRepository.GetFysiskKnudeByIdAsync(id);

                return knude;
            }
            catch (Exception ex)
            {
                // Handle exceptions appropriately
                Console.WriteLine($"An error occurred: {ex.Message}");
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public async Task<int> GetKnudeAntal()
        {
            try
            {
                var antal = await _knudeRepository.GetKnudeCount();
                return antal;
            }
            catch (Exception ex)
            {
                // Handle exceptions appropriately
                Console.WriteLine($"An error occurred: {ex.Message}");
                return 0; // or throw, depending on your error handling strategy
            }
        }   
        public async Task<List<DandasKnude>> GetKnudeListe(int start, int count)
        {
            try
            {
                var knudeListe = await _knudeRepository.KnudeListe(start, count);
                return knudeListe;
            }
            catch (Exception ex)
            {
                // Handle exceptions appropriately
                Console.WriteLine($"An error occurred: {ex.Message}");
                return new List<DandasKnude>(); // or throw, depending on your error handling strategy
            }
        }
        public async Task<List<DandasKnude>> GetKnuder()
        {
            return await GetKnudeListe(0, await GetKnudeAntal());
        }
        //public async Task<KnudeDto?> GetKnudeById(int id)
        //{
        //    var knude = await _db.GetKnudeById(id);
        //    if (knude == null) return null;

        //    // Map fra Knude entity til KnudeDto
        //    return new KnudeDto { /* mapping */ };
        //}
    }
}