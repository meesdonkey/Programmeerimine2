using System.Collections.Generic;

namespace KooliProjekt.Application.Infrastructure.Paging
{
    public class PagedResult<T> : PagedResultBase
    {
        public IList<T> Results { get; set; }

        public PagedResult()
        {
            Results = new List<T>();
        }

        public static PagedResult<T> Empty()
        {
            return new PagedResult<T>
            {
                Results = new List<T>(),
                CurrentPage = 1,
                PageCount = 0,
                PageSize = 0,
                RowCount = 0
            };
        }
    }
}