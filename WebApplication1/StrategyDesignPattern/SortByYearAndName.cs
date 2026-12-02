using Common.Interfaces;
using Common.Models;

namespace WebApplication1.StrategyDesignPattern
{
    public class SortByYearAndName : ISortingPolicy
    {
        public IQueryable<Book> Sort(IQueryable<Book> books, bool ascending = true)
        {
            if (ascending)
                return books.OrderBy(x => x.PublishedYear).ThenBy(x=>x.Title);
            else return books.OrderByDescending(x => x.PublishedYear).ThenBy(x => x.Title); 
        }
    }
}
