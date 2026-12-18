namespace BookTracker.Models.DbModels
{
    public enum Mood: int
    {
        Stressed = 1,
        Happy = 2,
        Relaxed = 3,
        Tired = 4,
        Sad = 5
    }

    public enum  ReadingSpeed: int
    {
        Slow = 1,
        Medium = 2,
        Fast = 3
    }

    public enum Ownership : int
    {
        Owned = 1,
        Borrowed = 2,
        Stolen = 3
    }

    public enum ReadingStatus : int
    {
        WantToRead = 1,
        Reading = 2,
        Completed = 3,
        DNF = 4
    }
}
