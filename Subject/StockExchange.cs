using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockObserverDemo.Interfaces;
using StockObserverDemo.Models;

namespace StockObserverDemo.Subject
{
    public class StockExchange : ISubject
    {
        private readonly ConcurrentDictionary<string, decimal> _prices = new();
        private readonly ConcurrentDictionary<string, HashSet<IObserver>> _subs = new();
        private readonly object _lock = new();

        public void Subscribe(string ticker, IObserver observer)
        {
            if (observer is null) throw new ArgumentNullException(nameof(observer));
            if (string.IsNullOrWhiteSpace(ticker)) throw new ArgumentException("Ticker is required.", nameof(ticker));

            ticker = ticker.ToUpperInvariant();
            lock (_lock)
            {
                if (!_subs.TryGetValue(ticker, out var set))
                {
                    set = new HashSet<IObserver>();
                    _subs[ticker] = set;
                }
                if (!set.Add(observer))
                    Console.WriteLine($"[LOG] {observer.Name} уже подписан на {ticker}");
                else
                    Console.WriteLine($"[LOG] Подписка: {observer.Name} -> {ticker}");
            }
        }

        public void Unsubscribe(string ticker, IObserver observer)
        {
            ticker = ticker.ToUpperInvariant();
            lock (_lock)
            {
                if (_subs.TryGetValue(ticker, out var set) && set.Remove(observer))
                    Console.WriteLine($"[LOG] Отписка: {observer.Name} от {ticker}");
                else
                    Console.WriteLine($"[WARN] {observer.Name} не найден среди подписчиков {ticker}");
            }
        }

        public async Task SetPriceAsync(string ticker, decimal newPrice, string reason)
        {
            if (newPrice <= 0) throw new ArgumentOutOfRangeException(nameof(newPrice));

            ticker = ticker.ToUpperInvariant();
            _prices[ticker] = newPrice;
            var quote = new StockQuote(ticker, newPrice, DateTimeOffset.Now, reason);
            Console.WriteLine($"[QUOTE] {ticker} = {newPrice.ToString("C", new System.Globalization.CultureInfo("kk-KZ"))}  ({reason})");

            List<IObserver> targets;
            lock (_lock)
            {
                targets = _subs.TryGetValue(ticker, out var set) ? set.ToList() : new List<IObserver>();
            }

            // Асинхронные уведомления наблюдателей с фильтрацией
            var tasks = new List<Task>();
            foreach (var obs in targets)
            {
                if (!obs.ShouldNotify(quote)) continue;
                tasks.Add(NotifyObserverAsync(obs, quote));
            }
            await Task.WhenAll(tasks);
        }

        private static async Task NotifyObserverAsync(IObserver obs, StockQuote quote)
        {
            try
            {
                await obs.UpdateAsync(quote);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Ошибка при уведомлении {obs.Name}: {ex.Message}");
            }
        }

        // Отчёт по подпискам
        public string BuildSubscriptionsReport()
        {
            lock (_lock)
            {
                var lines = new List<string> { "=== Подписки биржи ===" };
                foreach (var kv in _subs.OrderBy(k => k.Key))
                {
                    var observers = kv.Value.Select(o => o.Name).OrderBy(n => n).ToArray();
                    lines.Add($"{kv.Key}: {string.Join(", ", observers)}");
                }
                return string.Join(Environment.NewLine, lines);
            }
        }
    }
}