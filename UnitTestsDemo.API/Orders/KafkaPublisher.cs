namespace UnitTestsDemo.API.Orders;

// Zastupuje skutočného Kafka klienta. Pre demo iba vypíše správu do konzoly.
public class KafkaPublisher
{
    public void Publish(string topic, string message) =>
        Console.WriteLine($"[Kafka:{topic}] {message}");
}
