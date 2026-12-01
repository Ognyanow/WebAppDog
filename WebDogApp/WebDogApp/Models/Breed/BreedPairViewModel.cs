using System.ComponentModel.DataAnnotations;

namespace WebDogApp.Models.Breed
{
    public class BreedPairViewModel
    {
        public int id { get; set; }
        [Display(Name = "Breed")]
        public string Name { get; set; } = null!;
    }
}
