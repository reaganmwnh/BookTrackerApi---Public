namespace BookTracker.Exceptions
{
    public class ReviewNotFoundException : Exception
    {
        public ReviewNotFoundException(int id)
         : base($"The review with the id {id} does not exist") { }
    }
}
