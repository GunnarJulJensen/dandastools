namespace DandasTools.DTOs;

/// <summary>
/// Data Transfer Object for Ledning (Pipeline) entity.
/// </summary>
public class LedningDto
{
    public int Id { get; set; }
    public int OpstroemKnudeId { get; set; }
    public int NedstroemKnudeId { get; set; }
    public decimal? DobbeltlednNr { get; set; }
    public short? LednfunktionKode { get; set; }
    public short? TypeAfloebKode { get; set; }
    public short? KategoriAfloebKode { get; set; }
    public short? TransportKode { get; set; }
    public short? BeligEjerKode { get; set; }

    // Parameters
    public short? ParameterD { get; set; }
    public short? ParameterKtrafik { get; set; }
    public short? ParameterK { get; set; }
    public short? ParameterE { get; set; }
    public short? ParameterG { get; set; }

    public short? BelaegningKode { get; set; }
    public decimal? Skadesprocent { get; set; }
    public decimal? Renoveringsindeks { get; set; }

    // Dates
    public DateTime? DatoEtableret { get; set; }
    public DateTime? DatoHistorisk { get; set; }
    public short? StatusKode { get; set; }
    public DateTime? StatusDato { get; set; }

    public string? Bemaerkning { get; set; }
    public int? Qfuldtloebende { get; set; }

    // Company references
    public int? EntreprenoerId { get; set; }
    public int? TilsynId { get; set; }
    public int? ProjekterendeId { get; set; }
    public int? DriftsansvarligId { get; set; }

    public string? KanSlettes { get; set; }
    public int? LokalitetId { get; set; }
    public string? Initialer { get; set; }
    public DateTime? DatoOprettet { get; set; }
    public DateTime? DatoOpdateret { get; set; }
    public int? EjerfordelingId { get; set; }
    public short? TilladTilslutKode { get; set; }
    public string? UdeladAdvarsel { get; set; }
}
