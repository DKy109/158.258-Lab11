using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;
using MVC2.Models;
namespace MVC2.Models
{
    public class UniversityCampus
    {
        [Key]
        public int ID { get; set; }

        [Display(Name = "Campus Name")]
        [Required(ErrorMessage = "The campus name cannot be blank")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Please enter a campus name between 3 and 50 characters in length")]
        [RegularExpression(@"^[A-Z]+[a-zA-Z''-'\s]*$", ErrorMessage = "Please enter a campus name beginning with a capital letter and enter only letters and spaces.")]
        public string Name { get; set; }

        // Navigation property - collection of students
        public virtual ICollection<Student> Students { get; set; }
    }
}