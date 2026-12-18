namespace BookTracker.Exceptions
{
    public class UserSettingsNotFoundException : Exception
    {
        public UserSettingsNotFoundException()
            : base("Settings have not been found for the user profile") { }
    }
}
