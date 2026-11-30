using System.ComponentModel.DataAnnotations;
using aspnet_pro031_ModelValidations_RegistrationForm.CustomValidators;
namespace aspnet_pro031_ModelValidations_RegistrationForm.Models
{
    public class Person
    {

        [Required(ErrorMessage = "{0} can't be null")]
        [Display(Name = "User name")]
        [StringLength(13, MinimumLength = 5, ErrorMessage = "{0} length should be between 5 and 13")]
        [RegularExpression("^[A-Za-z0-9]*$", ErrorMessage = "{0} should contains only alphabets")]
        public string? PersonName { get; set; }

        [EmailAddress(ErrorMessage = "{0} should be proper Email Address")]
        [Required(ErrorMessage = "{0} is requried")]

        public string? Email { get; set; }
        [Phone(ErrorMessage = "{0} should be proper Phone Number")]
        [Required(ErrorMessage = "{0} is requried")]

        public string? Phone { get; set; }

        [Required(ErrorMessage = "{0} is requried")]

        public string? Password { get; set; }

        [Compare("Password", ErrorMessage = "{0} and {1} do not match")]
        [Display(Name = "Re-Enter the Password")]
        [Required(ErrorMessage = "{0} is requried")]
        public string? ConfirmPassword { get; set; }

        [Range(0, 100, ErrorMessage = "the {0} should be between {1} and {2}")]
        [Required(ErrorMessage = "{0} is requried")]

        public double? Price { get; set; }

        [MinimumYearValidationAttribute(2015, ErrorMessage = "Date of Birth Shouldn't be less than {0}")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage ="Tags are required can't be null ")]
        public List<string?> Tags { get; set; }=new List<string>();

        public override string ToString()
        {
            return $"Person info, Name: {PersonName}  ,Email:{Email}  ,Phone:{Phone}  ,Password:{Password}  ,PasswordConfirm:{ConfirmPassword}  ,Price:{Price} , Date of Birth: {DateOfBirth}, Tags:{string.Join(" ",Tags)}";
        }

    }
}
 