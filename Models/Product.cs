using System.ComponentModel.DataAnnotations;

namespace MVC2.Models
{
    public class Product
    {
        [Key]
        public int ID { get; set; }

        [Display(Name = "Product Name")]
        [Required(ErrorMessage = "The product name cannot be blank")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Please enter a product name between 3 and 50 characters in length")]
        [RegularExpression(@"^[a-zA-Z0-9,\s]*$", ErrorMessage = "Please enter a product name made up of only letters, numbers and spaces")]
        public string Name { get; set; }

        [Display(Name = "Price")]
        [Required(ErrorMessage = "The product price cannot be blank")]
        [Range(0.10, 10000, ErrorMessage = "Please enter a product price between 0.10 and 10000")]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal Price { get; set; }

        [Display(Name = "Description")]
        [Required(ErrorMessage = "The product description cannot be blank")]
        [StringLength(200, MinimumLength = 10, ErrorMessage = "Please enter a product description between 10 and 200 characters in length")]
        [RegularExpression(@"^[a-zA-Z0-9,\s]*$", ErrorMessage = "Please enter a product description made up of only letters, numbers and spaces")]
        public string Description { get; set; }

        public int? CategoryID { get; set; }

        [Display(Name = "Category")]
        public virtual Category Category { get; set; }
    }
}