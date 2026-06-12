namespace Unit_Conversion_API.Models
{
    public class ConversionCategory
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public ICollection<Unit> Units { get; set; }
    }
}
