using System.ComponentModel.DataAnnotations;

namespace aspnet_pro031_ModelValidations_RegistrationForm.CustomValidators
{
    public class MinimumYearValidationAttribute :ValidationAttribute
    {
        int? MinimumYear { get; set; } = 2000;

        public MinimumYearValidationAttribute() { }
        public MinimumYearValidationAttribute(int MinYear)
        {
            MinimumYear= MinYear;

        }
        string? DefaultErrorMessage { get; set; } = "Year should be not less than {0}";
        string Name = "dataOfBirth";
        protected override ValidationResult? IsValid(object? value,ValidationContext validationContext)
        {
            DateTime date=(DateTime)value;
           
            if (value != null)
            {
                if (date.Year >= MinimumYear) {

                    return new ValidationResult(String.Format(ErrorMessage ?? DefaultErrorMessage,MinimumYear));


                }
                else
                    return ValidationResult.Success;


            }
            else
                return null;
        }
    }
}
