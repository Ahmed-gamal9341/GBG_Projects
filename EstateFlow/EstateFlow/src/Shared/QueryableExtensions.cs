namespace EstateFlow.src.Shared
{
    public static class QueryableExtensions
    {
        public static IQueryable<T> Paginate<T>(this IQueryable<T> query, int pageNumber, int pageSize)
        {
            if (pageNumber < 1)
                pageNumber = 1;
            if (pageSize < 1)
                pageSize = 5;

            return query.Skip((pageNumber - 1) * pageSize).Take(pageSize);
        }
    }
}