using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace MVC2.Models
{
    public class Student
    {
        [Key]
        public int ID { get; set; }

        [Display(Name = "Student Name")]
        [Required(ErrorMessage = "The student name cannot be blank")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Please enter a student name between 3 and 50 characters in length")]
        [RegularExpression(@"^[A-Z]+[a-zA-Z''-'\s]*$", ErrorMessage = "Please enter a student name beginning with a capital letter and enter only letters and spaces.")]
        public string Name { get; set; }

        [Display(Name = "Address")]
        [Required(ErrorMessage = "The address cannot be blank")]
        [StringLength(200, MinimumLength = 10, ErrorMessage = "Please enter an address between 10 and 200 characters in length")]
        public string Address { get; set; }

        public int? CampusID { get; set; }

        [ForeignKey("CampusID")]
        [Display(Name = "Campus")]
        public virtual UniversityCampus Campus { get; set; }
    }
}