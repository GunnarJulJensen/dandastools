using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ddxDb.FolderAnalyse
{
    public static class DocumentFinder
    {

        public static IEnumerable<string> Find(string? path, IEnumerable<string> exts)
        {
            var result = new List<string>();
            if (path == null) return result;

            if (!Directory.Exists(path)) return result;
            foreach (var ext in exts)
            {
                var search = ext.StartsWith('.') ? $"*{ext}" : $"*.{ext}";
                result.AddRange(Directory.GetFiles(path, search, SearchOption.AllDirectories));
            }
            return result;
        }
    }
}
