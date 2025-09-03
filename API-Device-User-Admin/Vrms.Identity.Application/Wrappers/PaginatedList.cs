// using Microsoft.EntityFrameworkCore;
//
// namespace Avinyacrm.Contact.Application.Wrappers;
//     public class PaginatedList<T>
//     {
//         public int CurrentPage { get; }
//         public int PageSize { get; }
//         public int TotalRecord { get; }
//         public int PageCount { get; }
//         public List<T> Items { get; } = new List<T>();
//         public bool HasPreviousPage => CurrentPage > 1;
//         public bool HasNextPage => CurrentPage < PageCount;
//
//         public PaginatedList(int currentPage, int pageSize, int count, List<T> items)
//         {
//             CurrentPage = currentPage;
//             PageSize = pageSize;
//             TotalRecord = count;
//             PageCount = (int)Math.Ceiling(count / (double)pageSize);
//             Items = items;
//         }
//
//         // Include your asynchronous method for pagination
//         public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> query, int currentPage, int pageSize, CancellationToken cancellationToken)
//         {
//             int count = await query.CountAsync(cancellationToken);
//             var items = await query.Skip((currentPage - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
//             return new PaginatedList<T>(currentPage, pageSize, count, items);
//         }
//     }
//


namespace Vrms.Identity.Application.Wrappers
{
    public class PaginatedList<T>
    {
        public List<T> Items { get; private set; }
        public int CurrentPage { get; private set; }
        public int PageSize { get; private set; }
        public int TotalRecord { get; private set; }
        public int TotalPages => (int)Math.Ceiling(TotalRecord / (double)PageSize);

        public PaginatedList(List<T> items, int count, int pageNumber, int pageSize)
        {
            Items = items;
            TotalRecord = count;
            CurrentPage = pageNumber;
            PageSize = pageSize;
        }

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;

        public static PaginatedList<T> Create(IList<T> source, int pageNumber, int pageSize)
        {
            var count = source.Count;
            var items = source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
            return new PaginatedList<T>(items, count, pageNumber, pageSize);
        }
    }
}
