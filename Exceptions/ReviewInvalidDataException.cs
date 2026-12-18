namespace BookTracker.Exceptions
{
    public class ReviewInvalidDataException : Exception
    {
        public ReviewInvalidDataException()
           : base("This data is not valid for Book Tracker db") { }
    }
}

