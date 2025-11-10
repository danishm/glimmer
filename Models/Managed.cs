using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Glimmer.Models
{
    public class BloodGlucoseReading
    {
        [JsonPropertyName("value")]
        public long Value { get; set; }

        [JsonPropertyName("timestamp")]
        public LLUTimestamp Timestamp { get; set; }
    }

    public class BloodGlucoseGraph
    {
        [JsonPropertyName("patient_id")]
        public string PatientID { get; set; }

        [JsonPropertyName("values")]
        public List<BloodGlucoseReading> Values { get; set; }
    }
}
