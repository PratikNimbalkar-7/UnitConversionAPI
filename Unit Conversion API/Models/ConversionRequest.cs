namespace Unit_Conversion_API.Models
{
    public class ConversionRequest
    {
        public string Category { get; set; }

        public string FromUnit { get; set; }

        public string ToUnit { get; set; }

        public double Value { get; set; }
    }
}
