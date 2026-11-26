using System.ComponentModel.DataAnnotations;

namespace aspnet_pro031_ModelValidations_RegistrationForm.Models
{
    public class Person
    {

        [Required]
        public string? PersonName { get; set; }
        
        public string? Email {  get; set; }
        public string? Phone {  get; set; }
        [Required]

        public string? Password {  get; set; }
        
        [Compare("Password", ErrorMessage="Isn't Match the password")]
        public string? ConfirmPassword { get; set; }
        public double? Price {  get; set; }

        public override string ToString()
        {
            return $"Person info, Name: {PersonName},Email:{Email},Phone:{Phone},Password:{Password},PasswordConfirm:{ConfirmPassword},Price:{Price}";
        }

    }
}
