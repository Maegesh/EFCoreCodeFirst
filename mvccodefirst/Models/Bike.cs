using System.ComponentModel.DataAnnotations;

namespace mvccodefirst.Models
{
    public class Bike
    {
        [Key]
        public int BikeId { get; set; }

        [Required]
        public string BikeName { get; set; }
        public string BikeBrand { get; set; }
        public string BikePrice { get; set; }
    }
}
