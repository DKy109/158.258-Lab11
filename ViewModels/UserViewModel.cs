using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace MVC2.ViewModels
{
    public class UserViewModel
    {
        public string Id { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Roles")]
        public IEnumerable<string> Roles { get; set; }

        [Display(Name = "All Roles")]
        public IEnumerable<SelectListItem> AllRoles { get; set; }
    }

    public class UserIndexViewModel
    {
        public List<UserViewModel> Users { get; set; }
    }
}