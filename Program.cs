using System;
using System.Threading.Tasks;
using StockObserverDemo.Observers;
using StockObserverDemo.Subject;

namespace StockObserverDemo
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Stock Observer Demo (Observer + async) ===");
            var ex = new StockExchange();

            var trader = new TraderConsoleObserver("Трейдер Дарын", minPrice: 10m);
            var bot = new AutoTraderBot("MeanReverter", buyBelow: 12m, sellAbove: 18m);
            var mail = new EmailNotifier("darynb@gmail.com", threshold: 17m);

            ex.Subscribe("ABC", trader);
            ex.Subscribe("ABC", bot);
            ex.Subscribe("XYZ", trader);
            ex.Subscribe("XYZ", mail);

            Console.WriteLine(ex.BuildSubscriptionsReport());

            // Имитация потока котировок
            await ex.SetPriceAsync("ABC", 11.2m, "Открытие рынка");
            await ex.SetPriceAsync("XYZ", 16.5m, "Промежуточный отчёт");
            await ex.SetPriceAsync("ABC", 9.8m,  "Негативные новости");
            await ex.SetPriceAsync("XYZ", 17.4m, "Позитивные новости");
            await ex.SetPriceAsync("ABC", 18.9m, "Отскок");

            // Отписка и новое событие
            ex.Unsubscribe("ABC", trader);
            await ex.SetPriceAsync("ABC", 13.3m, "Консолидация");
        }
    }
}