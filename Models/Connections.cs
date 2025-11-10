using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Glimmer.Models
{
    public class LLUConnectionsResponse
    {
        public long Status { get; set; }
        
        [JsonPropertyName("data")]
        public List<LLUConnection> Data { get; set; }
        
        public LLLULoginResponseAuthTicket Ticket { get; set; }
    }

    public class LLUConnection
    {
        public string ID { get; set; }
        public string PatientID { get; set; }
        public string Country { get; set; }
        public long Status { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public LLUGlucoseMeasurement GlucoseMeasurement { get; set; }
        public LLUGlucoseMeasurement GlucoseItem { get; set; }
    }

    public class LLUGlucoseMeasurement
    {
        [JsonPropertyName("Timestamp")]
        public LLUTimestamp Timestamp { get; set; }
        
        public long Type { get; set; }
        
        [JsonPropertyName("TrendArrow")]
        public long TrendArrow { get; set; }
        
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
