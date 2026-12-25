// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MS-PL license.
// See the LICENSE file in the project root for more information.
#nullable enable
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using MvvmCross.Base;
using Newtonsoft.Json;

namespace MvvmCross.Plugin.Json
{
    [Preserve(AllMembers = true)]
    [RequiresUnreferencedCode("Uses Newtonsoft.Json which may not be fully preserved in trimming scenarios")]
    public class MvxJsonConverter
        : IMvxJsonConverter
    {
        public JsonSerializerSettings Settings { get; set; }

        public MvxJsonConverter()
        {
            Settings = new JsonSerializerSettings
            {
                Formatting = Formatting.None,
            };
        }

        public T? DeserializeObject<T>(string inputText)
        {
            return JsonConvert.DeserializeObject<T>(inputText, Settings);
        }

        public object? DeserializeObject(Type type, string inputText)
        {
            if (type == null)
                throw new ArgumentNullException(nameof(type));

            return JsonConvert.DeserializeObject(inputText, type, Settings);
        }

        public T? DeserializeObject<T>(Stream stream)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            // 不关闭调用方传入的流；兼容 BOM（UTF-8/UTF-16 等），与上游 System.Text.Json 行为对齐
            using var streamReader = new StreamReader(
                stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: 1024, leaveOpen: true);
            using var jsonReader = new JsonTextReader(streamReader)
            {
                CloseInput = false,
            };

            var serializer = JsonSerializer.Create(Settings);
            return serializer.Deserialize<T>(jsonReader);
        }

        public string SerializeObject(object toSerialise)
        {
            return JsonConvert.SerializeObject(toSerialise, Settings);
        }
    }
}
