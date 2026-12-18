namespace BookTracker.Exceptions
{
    public class BookInvalidDataException : Exception
    {
        public BookInvalidDataException()
           : base("This data is not valid for Book Tracker db") { }
    }
}
