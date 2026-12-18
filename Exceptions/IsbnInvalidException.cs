namespace BookTracker.Exceptions
{
    public class IsbnInvalidException : Exception
    {
        public IsbnInvalidException()
            : base("This Isbn number is invalid") { }
    }
}
