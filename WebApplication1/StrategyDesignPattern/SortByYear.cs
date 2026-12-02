using Common.Interfaces;
using Common.Models;

namespace WebApplication1.StrategyDesignPattern
{
    public class SortByYear : ISortingPolicy
    {
        public IQueryable<Book> Sort(IQueryable<Book> books, bool ascending = true)
        {
            if (ascending)
                return books.OrderBy(x => x.PublishedYear);
            else return books.OrderByDescending(x => x.PublishedYear);
        }
    }
}
