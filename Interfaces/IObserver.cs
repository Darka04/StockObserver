using System.Threading.Tasks;
using StockObserverDemo.Models;

namespace StockObserverDemo.Interfaces
{
    public interface IObserver
    {
        string Name { get; }
        Task UpdateAsync(StockQuote quote);
        bool ShouldNotify(StockQuote quote); // фильтр уведомлений у наблюдателя
    }
}