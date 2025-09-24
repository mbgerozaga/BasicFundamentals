using System.ComponentModel.DataAnnotations;

namespace BasicEcommerce.Models
{
    public class Country
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string CountryCode { get; set; }
    }
}
