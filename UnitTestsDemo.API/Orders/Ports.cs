namespace UnitTestsDemo.API.Orders;

// Hranice voči vonkajšiemu svetu: za týmito rozhraniami je databáza, API, súbor a Kafka.

public interface IExchangeRateProvider
{
    Task<decimal> GetRate(string currency);
}

public interface IOrderRepository
{
    void Add(Order order);
    Order? Get(Guid id);
}

public interface IOrderLog
{
    void Append(Order order);
}

public interface IOrderPublisher
{
    void Publish(Order order);
}
