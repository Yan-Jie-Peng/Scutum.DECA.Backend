using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Scutum.IIoT.Helpers
{
    /// <summary>
    /// 兼容设备侧常见日期字符串（空格或 T 分隔）的 DateTime 反序列化。
    /// </summary>
    public class FlexibleDateTimeJsonConverter : JsonConverter<DateTime>
    {
        private static readonly string[] SupportedFormats =
        {
            "yyyy-MM-dd HH:mm:ss",
            "yyyy-MM-dd'T'HH:mm:ss",
            "yyyy-MM-dd'T'HH:mm:ss.fff",
            "yyyy-MM-dd'T'HH:mm:ss.fffK",
            "O",
        };

        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var text = reader.GetString();
            if (string.IsNullOrWhiteSpace(text))
                return default;

            if (DateTime.TryParseExact(
                    text,
                    SupportedFormats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeLocal,
                    out var exact))
            {
                return exact;
            }

            if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var parsed))
            {
                return parsed;
            }

            throw new JsonException($"Cannot parse DateTime: {text}");
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString("O", CultureInfo.InvariantCulture));
        }
    }
}
