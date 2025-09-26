using System.ComponentModel.DataAnnotations;

namespace BasicEcommerce.Models
{
    public class Brand
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
        public required int CountryId { get; set; }
        public Country? Country { get; set; }
    }
}
