namespace BookStore.Domain.Books.Entities;

public class GenreOption 
{
    public string GenreName => Genre.ToString();

    public Genre Genre { get; set; }

    public int NumberOfBooksInGenre { get; set; }
}
