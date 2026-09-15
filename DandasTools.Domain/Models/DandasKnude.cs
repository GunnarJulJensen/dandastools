 
using DandasTools.Core.enums;   
namespace DandasTools.Core.Models
{
    // <summary>
    // Represents the geometric and physical properties of a "knude" (node) in the Dandas system.
    public class DandasKnude

    {
        public int Id { get; init; }
        public string Knudenavn { get; init; } = string.Empty;

        // Rumlig egenskab repræsenteret som WKT (Well-Known Text)
        // F.eks. "POINT (523100.50 6123400.25)"
        public string? Wkt { get; init; }

        // Fysiske koter og dimensioner
        public decimal? Bundkote { get; init; }
        public decimal? Terraenkote { get; init; }
        public int? DiameterBreddeMm { get; init; }
        public string? Materiale { get; init; }
        public string? Form { get; init; }
        public KnudeKode KnudeKode { get; init; }

        public KategoriAfloeb KategoriAfloebKode { get; init; }
        public TypeAfloebKode TypeAfloebKode { get; init; }

        // Domænelogik: Hjælpemetode eller beregnet property
        public bool HarGeometri => !string.IsNullOrEmpty(Wkt);

        public decimal? DybdeMeter => Terraenkote.HasValue && Bundkote.HasValue
            ? Terraenkote.Value - Bundkote.Value
            : null;

    }


}
