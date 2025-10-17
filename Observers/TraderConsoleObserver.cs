using System;
using System.Threading.Tasks;
using StockObserverDemo.Interfaces;
using StockObserverDemo.Models;

namespace StockObserverDemo.Observers
{
    public class TraderConsoleObserver : IObserver
    {
        public string Name { get; }
        private readonly decimal? _minPrice;
        private readonly decimal? _maxPrice;

        public TraderConsoleObserver(string name, decimal? minPrice = null, decimal? maxPrice = null)
        {
            Name = name;
            _minPrice = minPrice;
            _maxPrice = maxPrice;
        }

        public bool ShouldNotify(StockQuote quote)
        {
            if (_minPrice.HasValue && quote.Price < _minPrice.Value) return false;
            if (_maxPrice.HasValue && quote.Price > _maxPrice.Value) return false;
            return true;
        }
        private static string FormatMoney(decimal value) =>
            value.ToString("C", new System.Globalization.CultureInfo("kk-KZ"));

        public Task UpdateAsync(StockQuote quote)
        {
            Console.WriteLine(
                $"[{Name}] получил обновление: {quote.Ticker} -> {FormatMoney(quote.Price)}  Причина: {quote.Reason}");
            return Task.CompletedTask;
        }
    }
}