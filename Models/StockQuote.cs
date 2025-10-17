using System;

namespace StockObserverDemo.Models
{
    public record StockQuote(string Ticker, decimal Price, DateTimeOffset Timestamp, string Reason);
}