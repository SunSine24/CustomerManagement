using System.ComponentModel.DataAnnotations;
namespace CustomerManagement.Model
{
    public class Customer
    {

        public int CustomerId { get; set; }

        [Required(ErrorMessage ="Customer name is required")]
        public string CustomerName { get; set; }


        [Required(ErrorMessage ="Email is requred")]
        [EmailAddress(ErrorMessage ="Enter a vaild email")]
        public string Email { get; set; }

        [Required]
        [Range(18,100,ErrorMessage ="Age must be between 18 to 100")]
        public int Age { get; set; }

        [Required]
        public string City { get; set; }

        public string? PhoneNumber { get; set; }
    }
}
