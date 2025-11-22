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
        private readonly LLUGlucoseMeasurement _measurement;

        public BloodGlucoseReading(LLUGlucoseMeasurement measurement)
        {
            _measurement = measurement;
        }

        public long Value => _measurement.Value;
        public LLUTimestamp Timestamp => _measurement.Timestamp;
        public long TrendArrow => _measurement.TrendArrow;
        public string Color =>
            _measurement.MeasurementColor switch
            {
                1 => "green",
                2 => "yellow",
                3 => "orange",
                4 => "red",
                _ => "unknown"
            };
    }

    public class BloodGlucoseGraph
    {
        [JsonPropertyName("patient_id")]
        public string PatientID { get; set; }

        [JsonPropertyName("values")]
        public List<BloodGlucoseReading> Values { get; set; }
    }
}
