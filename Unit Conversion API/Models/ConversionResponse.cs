namespace Unit_Conversion_API.Models
{
    public class ConversionResponse
    {
        public double OriginalValue { get; set; }

        public string FromUnit { get; set; }

        public string ToUnit { get; set; }

        public double ConvertedValue { get; set; }
    }
}
