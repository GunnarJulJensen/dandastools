using DandasTools.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using DandasTools.Core.Services;
using System.Linq;
using System.IO;
using System;
using System.Threading.Tasks;

namespace DandasTools.Infrastructure.Repository
{
    public class DandasDb
    {
        
        private static DandasContext? _context;
        private DatabaseState _dbState;
        public DandasDb(DatabaseState dbState)
        {
            _dbState = dbState;
            
        }

        private string ConnectionString
        {
            get {
                if (string.IsNullOrEmpty(_dbState.SelectedDatabasePath))
                    return string.Empty;

                if (!File.Exists(_dbState.SelectedDatabasePath))
                {
                    throw new FileNotFoundException(_dbState.SelectedDatabasePath);
                }

                var ext = Path.GetExtension(_dbState.SelectedDatabasePath).ToLower();
                string connectionString = ext.Equals("accdb", StringComparison.OrdinalIgnoreCase) ?
                    @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" :
                    @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=";
                connectionString += _dbState.SelectedDatabasePath;
                return connectionString;
            }
        }

        public void CheckModel()
        {
            var db = new DandasContext(ConnectionString);
            var entities = db.Model.GetEntityTypes();
            foreach (var entity in entities)
            {

            }
        }
        public DandasContext DBContext
        {
            get
            {
                if (_context == null)       
                    _context = new DandasContext(ConnectionString);
                return _context;
            }
        }
        public async Task<Knude?>  GetKnudeById(int id)
        {
            try
            {
                var db = new DandasContext(ConnectionString);
                var result = await db.Knudes.AsQueryable().Where(w => w.Id == id).FirstOrDefaultAsync();
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
        public void TestAll(int id)
        {

            try
            {

                var db = new DandasContext(ConnectionString);
                if (db== null)
                {
                    Console.WriteLine("db is null");
                    return;
                }
                var brd = db.Brdokuments.ToList();
                var tilstlit = db.TilsluttetAdresses.ToList();
                var vej = db.Vejs.ToList();
                var bs = db.BroendTilstands.ToList();
                var tp = db.TvaerprofilBeskrs.ToList();
                var opland = db.Oplands.ToList();
                var oplandk = db.OplandKoords.ToList();
                var fk = db.Foringskatalogs.ToList();
                var dok = db.Dokuments.ToList();
                var dd = db.DokKnudes.ToList();
                var dol = db.Deloplands.ToList();
                var dr = db.Das5Tvrapports.ToList();
                var d5 = db.Das5Tvobs.ToList();
                var d = db.Daekselkatalogs.ToList();
                var bv = db.Brvurderings.ToList();
                var bb = db.BroendkatBunds.ToList();
                var bt = db.BroendkatTops.ToList();
                var bv2 = db.BroendkatVaegs.ToList();
                var b1 = db.BroendKlasses.ToList();
                var b2 = db.BroendKlasseLoebs.ToList();
                var b3 = db.BroendObservations.ToList(); 
                var b4 = db.KnudeHaendelses.ToList();


                var ea = db.Ejerandels.ToList();
                var ef = db.Ejerfordelings.ToList();
                var rt = db.RoerTrapezs.ToList();
                var ror2 = db.Roerkatalogs.ToList();
                var rt2 = db.RoerTvaerprofils.ToList();
                var uds = db.Udskillers.ToList();
                var till = db.Udloebstilladelses.ToList();
                var udl = db.Udloebs.ToList();
                //var iDs = db.Dellednings.Select(s => s.Id).OrderBy(s=> s).ToList();
                ////var knudeIds = db.Knudes.Select(s => s.Id).ToList();
                ////var opIds = db.Dellednings.Select(s => s.OpstroemKnudeId).Distinct().ToList();

                ////var notFound = opIds.Except(knudeIds).ToList();
                ////var notFound2 = knudeIds.Except(opIds).ToList();
                //foreach (int did in iDs)
                //{
                //    try
                //    {
                //        var delled = db.Dellednings.Where(w => w.Id == did).FirstOrDefault();
                //    }
                //    catch (System.Exception ex)
                //    {
                //        Console.WriteLine(did + " " + ex.Message);
                //    }
                //}


                // projection -> force IQueryable
                var dell = db.Dellednings
                    .AsQueryable()
                    .Select(s => new
                    {
                        s.Id,
                        s.LedningId,
                        s.OpstroemKnudeId,
                        s.NedstroemKnudeId,
                        s.DatoHistorisk,
                        s.Laengde,
                        s.RoerkatalogId,
                        s.SamlingsmetodeKode,
                        s.EtableretTidl,
                        s.DatoEtableret,
                        s.SidsteAnvendAar,
                        s.Pris,
                        s.Fald,
                        s.MaterialeKode,
                        s.Handelsmaal,
                        s.DiameterIndv,
                        s.HoejdeIndv,
                        s.OprindDimId,
                        s.TvaersnitKode,
                        s.RoerBetegnKode,
                        s.Godstykkelse,
                        s.RoerLaengde,
                        s.MedFod,
                        //s.TryktrinKode,
                        //s.Sdrkode,
                        //s.ForingskatalogId,
                        //s.SaneringKode,
                        //s.DatoSanering,
                        //s.DykkerKodeNavigation,
                        //s.Foringskatalog,
                        ////s.Knaekpunkts,
                        //s.LabelDellednings,
                        TypeAfloeb= s.Ledning.TypeAfloebKodeNavigation.Beskrivelse,
                        s.MaterialeKodeNavigation,
                        s.NedstroemKnude.Knudenavn,
                        s.OprNedstroemKote,
                        s.OprOpstroemskote, // ok

                        s.OprindDim,
                        OpNavn= s.OpstroemKnude.Knudenavn, // denne fejler - pludselig
                        //s.ProjektDellednings, 
                        //s.RoerBetegnKodeNavigation, 
                        //s.Roerkatalog,              
                        //s.SamlingsmetodeKodeNavigation, 
                        //s.SaneringFirma ,               
                        s.SaneringKodeNavigation, // fejler
                        s.SdrkodeNavigation,      // fejler
                        s.TryktrinKodeNavigation, // fejler
                        s.TvaersnitKodeNavigation, // fejler
                    }).ToList();
                //var del1 = db.Dellednings.Where(w => w.Id == 1).FirstOrDefault();
                //var res3 = db.Dellednings.Select(s => s).ToList();

                //var kom = db.KompleksBygvaerks.Select(o => o).ToList(); VIRKER IKKE
                var opr = db.Oprindelses.ToList();
                var opl = db.Oplands.ToList();

                var rex = db.Recipients.ToList();
                var dek = db.Deklarations.ToList();
                var dkoo = db.DeklarationKoords.ToList();



                var dak = db.Daeksels.ToList();
                

                var pr = db.Projekts.ToList();
                var dp = db.ProjektDellednings.ToList();
                var dk = db.ProjektKnudes.ToList();
                var dko = db.ProjektKoords.ToList();

                var pk = db.Pumpekarakteristiks.ToList();
                var ps = db.Pumpestations.ToList();
                var regu = db.Regulerings.ToList();
                var kabel = db.RoerKabels.ToList();

                var rors = db.RoerStandards.ToList();

                var ror = db.Roerkatalogs.ToList();
                var obs = db.Tvobs.ToList();
                var han = db.LednHaendelses.ToList();
                var tv = db.Tvinspektions.ToList();
                var rap = db.Rapports.ToList();

                var result17 = db.Knudes.AsQueryable().Where(w => w.Id == id).FirstOrDefault();
                var alle = db.Knudes.AsQueryable().Select(s => s).ToList();
                var geo = db.KnudeGeometris.AsQueryable().Select(s => s).ToList();


                var res0 = db.KBassins.AsQueryable().Select(s => s).ToList();
                var res01 = db.KBassinFunktions.AsQueryable().Select(s => s).ToList();
                var res02 = db.KBassinMateriales.AsQueryable().Select(s => s).ToList();
                var res = db.Bassins.AsQueryable().Select(s => s).ToList();

                var res1 = db.KKnudes.AsQueryable().Select(s => s).ToList();
                var res2 = db.Lednings.AsQueryable().Select(s => s).ToList();



                //return result;

            
            }
            catch (System.ArgumentNullException nex)
            {
                var mess = nex.ToString();
                Console.WriteLine(nex.Message);

            }
            catch (Exception ex)
            {
                var mess = ex.ToString();
                Console.WriteLine(ex.Message);

            }

        }

    }
}
