#nullable enable
using System;
using System.Collections.Generic;

namespace MvxGame.Editor.Cloud
{
    internal static class CloudMimeTypes
    {
        private static readonly Dictionary<string, string> Map =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [".json"] = "application/json",
                [".txt"] = "text/plain; charset=utf-8",
                [".xml"] = "application/xml",
                [".html"] = "text/html; charset=utf-8",
                [".csv"] = "text/csv",
                [".png"] = "image/png",
                [".jpg"] = "image/jpeg",
                [".jpeg"] = "image/jpeg",
                [".webp"] = "image/webp",
                [".gif"] = "image/gif",
                [".mp3"] = "audio/mpeg",
                [".ogg"] = "audio/ogg",
                [".wav"] = "audio/wav",
                [".mp4"] = "video/mp4",
                [".zip"] = "application/zip",
                [".bundle"] = "application/octet-stream",
                [".bytes"] = "application/octet-stream",
            };

        public static string Get(string? extension)
            => !string.IsNullOrEmpty(extension) && Map.TryGetValue(extension!, out var mime)
                ? mime
                : "application/octet-stream";
    }
}
