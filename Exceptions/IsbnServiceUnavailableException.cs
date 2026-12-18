
namespace BookTracker.Exceptions
{
    public class IsbnServiceUnavailableException : Exception
    {
        public IsbnServiceUnavailableException(string message, Exception inner) : base(message,inner) { }
        public IsbnServiceUnavailableException(Exception inner) : base(inner.Message) { }
        public IsbnServiceUnavailableException()
           : base("Isbn service has had an issue") { }
    }
}

