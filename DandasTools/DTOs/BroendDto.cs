namespace DandasTools.DTOs;

/// <summary>
/// Data Transfer Object for Broend (Manhole) entity.
/// </summary>
public class BroendDto
{
    public int KnudeId { get; set; }
    public short? BroendKode { get; set; }
    public string? Initialer { get; set; }
    public DateTime? DatoOprettet { get; set; }
    public DateTime? DatoOpdateret { get; set; }
}
