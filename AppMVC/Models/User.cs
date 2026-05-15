using System.ComponentModel.DataAnnotations;

namespace AppMVC.Models
{
    public class User {
        public int Id { get; set; }
        [Required(ErrorMessage ="This feild is required")]
        [MinLength(3)]
        [MaxLength(20)]
        public string Name { get; set; } 

        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Required]
        [Range(18,80)]
        public int Age { get; set; }

        [Required]
        public decimal? Score { get; set; }
    }

}
