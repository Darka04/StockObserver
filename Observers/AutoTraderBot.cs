using System;
using System.Threading.Tasks;
using StockObserverDemo.Interfaces;
using StockObserverDemo.Models;

namespace StockObserverDemo.Observers
{
    public class AutoTraderBot : IObserver
    {
        public string Name { get; }
        private readonly decimal _buyBelow;
        private readonly decimal _sellAbove;

        public AutoTraderBot(string name, decimal buyBelow, decimal sellAbove)
        {
            if (buyBelow <= 0 || sellAbove <= 0 || buyBelow >= sellAbove)
                throw new ArgumentException("Неверные пороги для бота.");

            Name = name;
            _buyBelow = buyBelow;
            _sellAbove = sellAbove;
        }

        public bool ShouldNotify(StockQuote quote) => true;

        private static string FormatMoney(decimal value) =>
            value.ToString("C", new System.Globalization.CultureInfo("kk-KZ"));

        public Task UpdateAsync(StockQuote quote)
        {
            if (quote.Price <= _buyBelow)
                Console.WriteLine($"[BOT:{Name}] Покупка {quote.Ticker} по {FormatMoney(quote.Price)} (<= {FormatMoney(_buyBelow)})");
            else if (quote.Price >= _sellAbove)
                Console.WriteLine($"[BOT:{Name}] Продажа {quote.Ticker} по {FormatMoney(quote.Price)} (>= {FormatMoney(_sellAbove)})");
            else
                Console.WriteLine($"[BOT:{Name}] Наблюдение за {quote.Ticker}: {FormatMoney(quote.Price)}");

            return Task.CompletedTask;
        }
    }
}