using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
namespace customevalidation.Models

    
{
    public class NospaceValidation:ValidationAttribute
    {
        protected override ValidationResult IsValid(object? value,ValidationContext validationContext)
        {
            if (value != null && Regex.IsMatch(value.ToString(), @"[^a-zA-Z0-9]"))
                return new ValidationResult("No special Charcters allowed");
            return ValidationResult.Success;
        }

    }
    
    public class Address
    {
        [Required]
        public string City { get; set; }
        [Required]
        public string Street { get; set; }
    }
    public class User
    {
        [NospaceValidation]
        [Required(ErrorMessage="Name is required")]
        [StringLength(50,MinimumLength =3,ErrorMessage ="Name must contain 3-50 characters")]
         public string Username { get; set; }
        [Required]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "password must contain 3-50 characters")]

        public string Password { get; set; }

        [Compare("Password",ErrorMessage ="Password must be same")]
        public string ConfirmPassword { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Range(18,50,ErrorMessage ="Age must be between 18-50")]
        public int Age { get; set; }

        public List<Address> Address { get; set; }
    }
}
