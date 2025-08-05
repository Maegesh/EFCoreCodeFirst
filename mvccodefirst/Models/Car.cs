using System.ComponentModel.DataAnnotations;

namespace mvccodefirst.Models
{
    public class Car
    {
        [Key]
        public int CarId { get; set; }

        [Required]
        public string CarName { get; set; }
        public string CarBrand { get; set; }
        public string CarPrice { get; set; }
    }
}
