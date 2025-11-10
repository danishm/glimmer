using System.Text.Json.Serialization;

namespace Glimmer.Models
{
    public class LLUConnectionsGraphResponse
    {
        public long Status { get; set; }
        
        [JsonPropertyName("data")]
        public LLUConnectionsGraphResponseData Data { get; set; }
        
        public LLLULoginResponseAuthTicket Ticket { get; set; }
    }

    public class LLUConnectionsGraphResponseData
    {
        public LLUConnection Connection { get; set; }
        public LLUGlucoseDataPoint[] GraphData { get; set; }
    }

    public class LLUGlucoseDataPoint
    {
        [JsonPropertyName("FactoryTimestamp")]
        public LLUTimestamp FactoryTimestamp { get; set; }
        
        [JsonPropertyName("Timestamp")]
        public LLUTimestamp Timestamp { get; set; }
        
        public long Type { get; set; }
        
        [JsonPropertyName("ValueInMgPerDl")]
        public long ValueInMgPerDl { get; set; }
        
        [JsonPropertyName("MeasurementColor")]
        public long MeasurementColor { get; set; }
        
        [JsonPropertyName("GlucoseUnits")]
        public long GlucoseUnits { get; set; }
        
        [JsonPropertyName("Value")]
        public long Value { get; set; }
        
        public bool IsHigh { get; set; }
        public bool IsLow { get; set; }
    }
}