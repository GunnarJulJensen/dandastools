using DandasTools.Core.enums;
using DandasTools.Core.Interfaces;
using DandasTools.Core.Models;
using DandasTools.Core.Services;
using DandasTools.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace DandasTools.Infrastructure.Repository
{
    public class KnudeRepository : DandasDb, IKnudeRepository
    {
        //private readonly DatabaseState _dbState;
        public KnudeRepository(DatabaseState dbState) : base(dbState)
        {

        }
        public async Task<DandasKnude?> GetFysiskKnudeByIdAsync(int id)
        {
            var result = await DBContext.Knudes
                .AsQueryable()
                .Where(k => k.Id == id).FirstOrDefaultAsync();


            if (result == null)
                return null;

            var wkt = (result.Xkoordinat is not null && result.Ykoordinat is not null) ?
                 $"POINT ({result.Xkoordinat} {result.Ykoordinat})" :
                 string.Empty;
            var dandasKnude = new DandasKnude
            {
                Id = result.Id,
                KnudeKode = (KnudeKode)result.KnudeKode,
                Knudenavn = result.Knudenavn,
                KategoriAfloebKode = result.KategoriAfloebKode is null ? KategoriAfloeb.Andet : (KategoriAfloeb)result.KategoriAfloebKode,
                TypeAfloebKode = result.TypeAfloebKode is null ? TypeAfloebKode.Andet : (TypeAfloebKode)result.TypeAfloebKode,
                Wkt = wkt,
            };

            return dandasKnude;
        }

        public Task<DandasKnude?> GetFysiskKnudeByNameAsync(string name)
        {
            throw new NotImplementedException();
        }

        public Task<List<DandasKnude>> GetFysiskeKnuderAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<int> GetKnudeCount()
        {
            return await DBContext.Knudes.CountAsync();
        }

        public async Task<List<DandasKnude>> KnudeListe(int start, int count)
        {
            if (DBContext == null || DBContext.Knudes == null)
            {
                return new List<DandasKnude>();
            }
            if (start < 0 || count <= 0 || start >= await GetKnudeCount())
            {
                return new List<DandasKnude>();
            }

            var knudes = (await DBContext.Knudes
                .OrderBy(k => k.Id)
                .ToListAsync())
                .Skip(start)
                .Take(count)
                .ToList();

            return knudes.Select(result =>
            {
                var wkt = (result.Xkoordinat is not null && result.Ykoordinat is not null)
                    ? $"POINT ({result.Xkoordinat} {result.Ykoordinat})"
                    : string.Empty;

                return new DandasKnude
                {
                    Id = result.Id,
                    KnudeKode = (KnudeKode)result.KnudeKode,
                    Knudenavn = result.Knudenavn,
                    KategoriAfloebKode = result.KategoriAfloebKode is null
                        ? KategoriAfloeb.Andet
                        : (KategoriAfloeb)result.KategoriAfloebKode,
                    TypeAfloebKode = result.TypeAfloebKode is null
                        ? TypeAfloebKode.Andet
                        : (TypeAfloebKode)result.TypeAfloebKode,
                    Wkt = wkt,
                };
            }).ToList();
        }

        public async Task<int> GetKnuderCount()
        {
            return await GetKnudeCount();
        }
    }
}
