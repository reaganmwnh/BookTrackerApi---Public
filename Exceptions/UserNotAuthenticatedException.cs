namespace BookTracker.Exceptions
{
    public class UserNotAuthenticatedException : Exception
    {
        public UserNotAuthenticatedException()
          : base("The user has not been authenticated") { }
    }
}
