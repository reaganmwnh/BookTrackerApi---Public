namespace BookTracker.Exceptions
{
    public class UserProfileNotFoundException : Exception
    {
        public UserProfileNotFoundException()
            : base("This login has no Book Tracker profile") { }
    }
}
