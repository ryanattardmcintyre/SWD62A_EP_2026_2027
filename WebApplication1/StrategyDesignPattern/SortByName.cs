using Common.Interfaces;
using Common.Models;

namespace WebApplication1.StrategyDesignPattern
{
    public class SortByName : ISortingPolicy
    {
        public IQueryable<Book> Sort(IQueryable<Book> books, bool ascending =true)
        {
            if(ascending)
                return books.OrderBy(x => x.Title);
            else return books.OrderByDescending(x => x.Title);
        }
    }
}
