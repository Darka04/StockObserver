using System;
using System.Threading.Tasks;
using StockObserverDemo.Interfaces;
using StockObserverDemo.Models;

namespace StockObserverDemo.Observers
{
    public class EmailNotifier : IObserver
    {
        public string Name => $"EmailNotifier({_email})";
        private readonly string _email;
        private readonly decimal _threshold;

        public EmailNotifier(string email, decimal threshold)
        {
            _email = email ?? throw new ArgumentNullException(nameof(email));
            _threshold = threshold;
        }

        public bool ShouldNotify(StockQuote quote) => quote.Price >= _threshold;

        private static string FormatMoney(decimal value) =>
            value.ToString("C", new System.Globalization.CultureInfo("kk-KZ"));

        public Task UpdateAsync(StockQuote quote)
        {
            Console.WriteLine(
                $"[EMAIL->{_email}] {quote.Ticker} достиг {FormatMoney(_threshold)}, текущая цена {FormatMoney(quote.Price)}. Причина: {quote.Reason}");
            return Task.CompletedTask;
        }
    }
}