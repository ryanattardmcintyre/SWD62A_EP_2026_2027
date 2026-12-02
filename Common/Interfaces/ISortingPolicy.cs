using Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Interfaces
{
    public interface ISortingPolicy
    {
        IQueryable<Book> Sort(IQueryable<Book> books, bool ascending = true);
    }
}
