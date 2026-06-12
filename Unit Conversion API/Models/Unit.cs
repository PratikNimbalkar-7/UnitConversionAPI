namespace Unit_Conversion_API.Models
{
    public class Unit
    {
        public int Id { get; set; }

        public int CategoryId { get; set; }

        public string Name { get; set; }

        public string Symbol { get; set; }

        public decimal ConversionFactor { get; set; }

        public ConversionCategory Category { get; set; }
    }
}
