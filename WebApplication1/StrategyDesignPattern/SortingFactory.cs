using Common.Interfaces;

namespace WebApplication1.StrategyDesignPattern
{
    public class SortingFactory
    {
        public ISortingPolicy Create(string choice)
        {
            switch (choice)
            {
                case "Sort By Year":
                    return new SortByYear();
                    break;

                case "Sort By Name":
                    return new SortByName();
                    break;

                default:
                    return new SortByYearAndName();
            }
        }
    }
}
