using Microsoft.AspNetCore.Mvc;
using aspnet_pro031_ModelValidations_RegistrationForm.Models;

namespace aspnet_pro031_ModelValidations_RegistrationForm.Controllers
{
    public class HomeController : Controller
    {
        [Route("register")]
        public IActionResult Index([FromBody] Person person)
        {

            if (!ModelState.IsValid) {

                List<string> errorsList = ModelState.Values.SelectMany(value => value.Errors).Select(error => error.ErrorMessage).ToList();
                //foreach(var value in ModelState.Values)
                //{
                //    foreach(var error in value.Errors)
                //    {
                //        errorsList.Add(error.ErrorMessage);
                //    }
                //}

                string resultErrors = string.Join("\n", errorsList);


                return BadRequest(resultErrors); ;
            
            
            }
            return Content($"{person}");
        }
    }
}
