using Microsoft.AspNetCore.Mvc;
using aspnet_pro030_reviewingControllers_ActionResults.Models;
namespace aspnet_pro030_reviewingControllers_ActionResults.Controllers
{
    [Route("getinfo")]
    public class HomeController : Controller
    {
        [Route("text")]
        public IActionResult GetTextInfo()
        {
            return new ContentResult{ Content="Welcome to the Online Bookstore!\r\n\r\nOur bookstore provides programming books, software engineering references, and technical learning resources.\r\n\r\nAvailable books: 25\r\nCategories: Programming, Database, Software Engineering\r\n\r\nThank you for visiting us.", ContentType= "text/plain" };
        }
        [Route("html")]
        public IActionResult GetHtmlInfo()
        {
            return Content("<!DOCTYPE html>\r\n<html>\r\n<head>\r\n    <title>Online Bookstore</title>\r\n</head>\r\n<body>\r\n    <h1>Welcome to Our Bookstore</h1>\r\n    <p>Discover technical books and learning resources.</p>\r\n\r\n    <h2>Featured Books</h2>\r\n    <ul>\r\n        <li>Clean Code - $45</li>\r\n        <li>The Pragmatic Programmer - $55</li>\r\n        <li>Design Patterns - $70</li>\r\n    </ul>\r\n\r\n    <button>Explore Books</button>\r\n</body>\r\n</html>", "text/html");

        }

        [Route("json")]
        public IActionResult GetJsonInfo()
        {
            Book book = new Book
            {
                Id = 3,
                Title = "Design Patterns",
                Author = "Gang of Four",
                Price = 700,
                IsAvailable = false
            };

            return new JsonResult(book);

            //return Content("{\r\n\"id\": 2,\r\n\"title\": \"The Pragmatic Programmer\",\r\n\"author\": \"David Thomas\",\r\n\"price\": 550,\r\n\"isAvailable\": true\r\n}", "application/json");
        }
        [Route("pdf")]
        public IActionResult GetPDFInfo()
        {
            return File("samuel_yacoub_photos.pdf", "application/pdf");
        }

        [Route("redtoaction")]
        public IActionResult GetInfoRedirectToAction()
        {
            return RedirectToAction( "GetJsonInfo");
        }

        [Route("youtube")]
        public IActionResult GetYoutube()
        {
            return Redirect("www.youtube.come");
        }

        [Route("local")]
        public IActionResult GetinfoRedierctLocal()
        {
            return LocalRedirect("~/getinfo/pdf");
        }



    }
}
