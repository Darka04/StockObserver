using System.Threading.Tasks;
using StockObserverDemo.Models;

namespace StockObserverDemo.Interfaces
{
    public interface ISubject
    {
        void Subscribe(string ticker, IObserver observer);
        void Unsubscribe(string ticker, IObserver observer);
        Task SetPriceAsync(string ticker, decimal newPrice, string reason);
    }
}