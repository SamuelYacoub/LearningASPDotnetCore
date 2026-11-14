using Microsoft.AspNetCore.Mvc;

namespace aspnet_pro029_IActionResultExample_OnlineLibraryValidation.Models
{
    public class Book
    {
        //[FromQuery]
        public int? BookId { get; set; }
        public string Author { get; set; }

        public override string ToString()
        {
           return $"Book Object - Book id: {BookId} ,Author:{Author}";
        }
    }
}
