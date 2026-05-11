using System.ComponentModel.DataAnnotations;

namespace ASC.Web.Areas.Accounts.Models
{
    public class CustomerViewModel
    {
        public string? Id { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string UserName { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }
    }

    public class CustomerListViewModel
    {
        public List<CustomerViewModel> Customers { get; set; }
    }
}
