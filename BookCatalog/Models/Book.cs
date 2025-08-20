using System.ComponentModel.DataAnnotations;

namespace BookCatalog.Models
{

    public class Book
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "Title is Required")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Author is required")]
        public string? Author { get; set; }


        [Required(ErrorMessage = "Genreis required")]
        public string? Genre { get; set; }

        [Required(ErrorMessage = "Date is requrired")]
        public string? PublishedDate { get; set; }


    }
}