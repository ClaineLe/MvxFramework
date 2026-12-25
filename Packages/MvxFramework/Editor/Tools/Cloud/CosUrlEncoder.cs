#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MvxGame.Editor.Cloud
{
    /// <summary>COS 要求的 RFC3986 严格百分号编码（unreserved 之外一律编码，十六进制大写）。</summary>
    internal static class CosUrlEncoder
    {
        public static string Encode(string? value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;

            var bytes = Encoding.UTF8.GetBytes(value!);
            var builder = new StringBuilder(bytes.Length * 3);
            foreach (var b in bytes)
            {
                if (IsUnreserved(b)) builder.Append((char)b);
                else builder.Append('%').Append(b.ToString("X2"));
            }

            return builder.ToString();
        }

        /// <summary>逐段编码，保留 '/'。</summary>
        public static string EncodePath(string path)
            => string.Join("/", path.Split('/').Select(Encode));

        /// <summary>生成规范化 query（按 key 排序，key/value 均编码）。</summary>
        public static string CanonicalQuery(IReadOnlyDictionary<string, string>? query)
        {
            if (query == null || query.Count == 0) return string.Empty;

            return string.Join("&", query
                .OrderBy(pair => pair.Key, StringComparer.Ordinal)
                .Select(pair => $"{Encode(pair.Key)}={Encode(pair.Value)}"));
        }

        private static bool IsUnreserved(byte b)
            => (b >= 'A' && b <= 'Z')
               || (b >= 'a' && b <= 'z')
               || (b >= '0' && b <= '9')
               || b == '-' || b == '_' || b == '.' || b == '~';
    }
}
