using System.Text.RegularExpressions;

namespace BookTracker.Services.Internal
{
    public static class TagNames
    {
        public const int MaxTagLength = 50;

        public static Dictionary<string, bool> DesiredTags(List<string> likeTags, List<string> dislikeTags)
        {

            ArgumentNullException.ThrowIfNull(likeTags);
            ArgumentNullException.ThrowIfNull(dislikeTags);

            var desired = new Dictionary<string, bool>();

            foreach (var name in likeTags.Select(Normalize).Where(n => n.Length > 0))
                desired.TryAdd(name, true);

            foreach (var name in dislikeTags.Select(Normalize).Where(n => n.Length > 0))
                desired.TryAdd(name, false);

            return desired;
        }

        public static string Normalize(string name)
        {
            if (name == null || name.Length == 0) return "";
            var normal = Regex.Replace(name, @"\s+", " ");
            return normal.Trim().ToLowerInvariant();
        }
    }
}
