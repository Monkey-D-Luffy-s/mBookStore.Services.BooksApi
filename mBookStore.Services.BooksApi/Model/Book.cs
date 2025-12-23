using System.ComponentModel.DataAnnotations;

namespace mBookStore.Services.BooksApi.Model
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Title { get; set; }

        public string Author { get; set; }
        public string? Genre { get; set; }
        public string? Publisher { get; set; }
        public string? ISBN { get; set; }
        public string? Language { get; set; }
        public string? Brand { get; set; }
        public decimal? Price { get; set; }
        public string? CoverImageUrl { get; set; }
        public string? ContentUrl { get; set; }
        public string? Content { get; set; }
        public string? publicationDate { get; set; }
        public string? Edition { get; set; }
        public string? Pages { get; set; }
        public string? availability { get; set; }
        public string? Format { get; set; }
        public string? SubTitle { get; set; }
        public string? Description { get; set; }
                     
        public string? Vector { get; set; }
    }
}
