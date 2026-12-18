namespace BookTracker.Services.Internal
{
    public static class Pagination
    {
        public const int DefaultPageSize = 10;
        public const int MaxPageSize = 50;

        public static (int pageNum, int pageSizeNum) CheckPageDefaults(int page, int pageSize)
        {
            var pageNum = page;
            if(page < 1)
            {
                pageNum = 1;
            }

            var pageSizeNum = Math.Clamp(pageSize, 1, 100);

            return (pageNum, pageSizeNum);
        }
    }
}
