using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Glimmer.Models
{
    public static class Constants
    {
        public const string LLUTimestampFormat = "M/d/yyyy h:mm:ss tt";
    }

    public class LLLULoginResponseAuthTicket
    {
        public required string Token { get; set; }
        public long Expires { get; set; }
        public long Duration { get; set; }

        public int DaysToExpiry()
        {
            var now = DateTime.UtcNow;
            var ticketExpiry = DateTimeOffset.FromUnixTimeSeconds(Expires).UtcDateTime;
            var difference = ticketExpiry - now;
            return (int)(difference.TotalHours / 24);
        }
    }

    [JsonConverter(typeof(LLUTimestampConverter))]
    public class LLUTimestamp
    {
        private readonly DateTime _dateTime;

        public LLUTimestamp(DateTime dateTime)
        {
            _dateTime = dateTime;
        }

        public static LLUTimestamp FromDateTime(DateTime dateTime) => new(dateTime);

        public DateTime ToDateTime() => _dateTime;

        public override string ToString() => _dateTime.ToString(Constants.LLUTimestampFormat);
    }

    public class LLUTimestampConverter : JsonConverter<LLUTimestamp>
    {
        public override LLUTimestamp Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var dateString = reader.GetString();
            if (dateString == null)
                throw new JsonException("Unable to parse timestamp: null value");

            if (DateTime.TryParseExact(dateString, Constants.LLUTimestampFormat, null, 
                System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
            {
                return new LLUTimestamp(parsedDate);
            }

            throw new JsonException($"Unable to parse timestamp: {dateString}");
        }

        public override void Write(Utf8JsonWriter writer, LLUTimestamp value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }
    }
}