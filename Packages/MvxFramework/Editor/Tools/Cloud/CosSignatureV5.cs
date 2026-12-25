#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace MvxGame.Editor.Cloud
{
    /// <summary>腾讯云 COS 签名 V5（q-sign-algorithm=sha1）。</summary>
    internal static class CosSignatureV5
    {
        public static string CreateAuthorization(
            CosCloudOptions options,
            string httpMethod,
            string canonicalUri,
            string canonicalQuery,
            IReadOnlyDictionary<string, string> headers,
            DateTimeOffset now)
        {
            var signTime = now.ToUnixTimeSeconds();
            var keyTime = now.Add(options.SignatureLifetime).ToUnixTimeSeconds();
            var signTimeText = $"{signTime};{keyTime}";

            var orderedHeaders = headers
                .Select(pair => new KeyValuePair<string, string>(pair.Key.ToLowerInvariant(), pair.Value ?? string.Empty))
                .OrderBy(pair => pair.Key, StringComparer.Ordinal)
                .ToArray();

            var headerList = string.Join(";", orderedHeaders.Select(pair => pair.Key));
            var headerText = string.Join("&", orderedHeaders.Select(pair => $"{pair.Key}={CosUrlEncoder.Encode(pair.Value)}"));

            var httpString = $"{httpMethod.ToLowerInvariant()}\n{canonicalUri}\n{canonicalQuery}\n{headerText}\n";
            var stringToSign = $"sha1\n{signTimeText}\n{Sha1Hex(httpString)}\n";

            var signKey = HmacSha1Hex(options.SecretKey, signTimeText);
            var signature = HmacSha1Hex(signKey, stringToSign);

            var queryKeyList = string.Join(";", canonicalQuery
                .Split(new[] { '&' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(part => part.Split('=')[0]));

            var builder = new StringBuilder(256);
            builder.Append("q-sign-algorithm=sha1");
            builder.Append("&q-ak=").Append(options.SecretId);
            builder.Append("&q-sign-time=").Append(signTimeText);
            builder.Append("&q-key-time=").Append(signTimeText);
            builder.Append("&q-header-list=").Append(headerList);
            builder.Append("&q-url-param-list=").Append(queryKeyList);
            builder.Append("&q-signature=").Append(signature);
            return builder.ToString();
        }

        private static string Sha1Hex(string text)
        {
            using var sha1 = SHA1.Create();
            return ToHex(sha1.ComputeHash(Encoding.UTF8.GetBytes(text)));
        }

        private static string HmacSha1Hex(string key, string text)
        {
            using var hmac = new HMACSHA1(Encoding.UTF8.GetBytes(key));
            return ToHex(hmac.ComputeHash(Encoding.UTF8.GetBytes(text)));
        }

        private static string ToHex(byte[] bytes)
        {
            var builder = new StringBuilder(bytes.Length * 2);
            foreach (var b in bytes) builder.Append(b.ToString("x2"));
            return builder.ToString();
        }
    }
}
