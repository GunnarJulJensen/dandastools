using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DandasTools.Core.enums
{
    public enum DandasGroup
    {
        None = -1,
        KnudeGroup = 0,
        LedningGroup = 1,
            
    }

    public enum DandasElement
    {
        None = -1,
        Knude = 0,
        Ledning = 1,
    }
    public enum  DandasVersion
    {
        None = -1,
        Dandas252 = 252,
        Dandas260 =260
    }

    public static class DandasGroupExtensions
    {
        public static string ToXmlName(this DandasGroup group) => group switch
        {
            DandasGroup.KnudeGroup => "KnudeGroup",
            DandasGroup.LedningGroup => "LedningGroup",
            _ => throw new ArgumentOutOfRangeException(nameof(group))
        };

        public static DandasGroup TryParseXmlName(string name, out DandasGroup group)
        {
            group = name switch
            {
                "KnudeGroup" => DandasGroup.KnudeGroup,
                "LedningGroup" => DandasGroup.LedningGroup,
                _ => DandasGroup.None
            };
            return group;
        }
    }

    public static class DandasElementExtensions
    {
        public static string ToXmlName(this DandasElement element) => element switch
        {
            DandasElement.Knude => "Knude",
            DandasElement.Ledning => "Ledning",
            _ => throw new ArgumentOutOfRangeException(nameof(element))
        };
        public static DandasElement TryParseXmlName(string name, out DandasElement element)
        {
            element = name switch
            {
                "Knude" => DandasElement.Knude,
                "Ledning" => DandasElement.Ledning,
                _ => DandasElement.None
            };
            return element;
        }
    }

    public static class DandasVersionExtensions
    {
        public static string ToXmlName(this DandasVersion version) => version switch
        {
            DandasVersion.Dandas252 => "Dandas250",
            DandasVersion.Dandas260 => "Dandas260",
            _ => throw new ArgumentOutOfRangeException(nameof(version))
        };
        public static DandasVersion TryParseXmlName(string name, out DandasVersion version)
        {
            version = name switch
            {
                "http://www.danva.dk/xml/schemas/dandas/20120102" => DandasVersion.Dandas252,
                "http://www.danva.dk/xml/schemas/dandas/20140701" => DandasVersion.Dandas260,
                _ => DandasVersion.None
            };
            return version;
        }
    }   
}
