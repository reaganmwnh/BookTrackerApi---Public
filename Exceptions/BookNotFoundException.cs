namespace BookTracker.Exceptions
{
    public class BookNotFoundException : Exception
    {
        public BookNotFoundException(int id)
          : base($"The book with this id {id} does not exist") { }

        public BookNotFoundException(string isbn)
          : base($"The book with this isbn {isbn} does not exist") { }
    }
}
