using System.Collections.Generic;

namespace MockMe.Model
{
    public record BookOwner
    {
        public string Name { get; init; }
        public int Age { get; init; }
        public IReadOnlyCollection<Book> Books { get; set; } = [];
    }
}
