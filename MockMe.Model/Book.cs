namespace MockMe.Model
{
    public record Book
    {
        public string Name { get; init; }
        public BookType Type { get; init; }
    }

    public enum BookType
    {
        Ebook,
        Hardcover,
        Paperback
    }
}
