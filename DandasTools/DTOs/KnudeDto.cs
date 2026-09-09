
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;

namespace DandasTools.DTOs;


/// <summary>
/// Data Transfer Object for Knude entity.
/// This decouples the service layer from the database entity.
/// </summary>
public class KnudeDto
{
    WKTReader reader = new WKTReader();
    WKTWriter writer = new WKTWriter();
    public KnudeDto()
    {
        
    }
    public int Id { get; set; }
    public string? Knudenavn { get; set; }
    public string? TidlKnudenavn { get; set; }
    public short KnudeKode { get; set; }
    public short? TypeAfloebKode { get; set; }
    public short? KategoriAfloebKode { get; set; }
    public int? OplandId { get; set; }
    public short? StatusKode { get; set; }
    public DateTime? Statusdato { get; set; }

    // Coordinates
    public decimal? Xkoordinat { get; set; }
    public decimal? Ykoordinat { get; set; }
    public string WKT { get { return writer.Write(new NetTopologySuite.Geometries.Point((double)(Xkoordinat ?? 0), (double)(Ykoordinat ?? 0))); } }

    // Kote values
    public decimal? Bundkote { get; set; }
    public decimal? Krydskote { get; set; }
    public decimal? KritiskKote { get; set; }
    public decimal? Terraenkote { get; set; }

    // Address information
    public int? Kommunenr { get; set; }
    public int? Vejkode { get; set; }
    public int? Husnummer { get; set; }
    public string? Husbogstav { get; set; }
    public string? Matrikelnummer { get; set; }

    // Physical properties
    public short? MaterialeKode { get; set; }
    public short? FormKode { get; set; }
    public int? DiameterBredde { get; set; }
    public int? BroendLaengde { get; set; }

    // Dates
    public string? EtableretTidl { get; set; }
    public DateTime? DatoEtableret { get; set; }
    public DateTime? DatoHistorisk { get; set; }
    public DateTime? DatoSanering { get; set; }
    public DateTime? DatoOprettet { get; set; }
    public DateTime? DatoOpdateret { get; set; }

    // Other properties
    public string? Bemaerkning { get; set; }
    public string? BemaerkGeometri { get; set; }
    public string? Initialer { get; set; }

    // Add other properties as needed for your use case
}
