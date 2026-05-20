using System.ComponentModel.DataAnnotations;

namespace UserCrud.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        [Display(Prompt="Enter your Full Name")]
        [MinLength(3)]
        [MaxLength(20)]
        public string Name { get; set; }
        [Required]
        [Display(Prompt = "Enter your Age")]
        [Range(18,80)]
        public int Age { get; set; }
        [Display(Prompt = "Enter your City Name")]
        [MinLength(3)]
        [MaxLength(20)]
        public string City { get; set; }
    }
}
