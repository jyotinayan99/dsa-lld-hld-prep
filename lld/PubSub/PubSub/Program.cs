namespace PubSub;

public class Broker
{
      private readonly Dictionary<string, Topic> _topics = new(StringComparer.Ordinal);

      public Topic CreateTopic(string topicName)
      {
            ArgumentException.ThrowIfNullOrWhiteSpace(topicName);

            var topic = new Topic(topicName);
            if (!_topics.TryAdd(topicName, topic))
                  throw new InvalidOperationException($"Topic '{topicName}' already exists.");

            return topic;
      }

      public void Subscribe(string topicName, Subscriber subscriber) =>
            GetTopic(topicName).Subscribe(subscriber);

      public void Unsubscribe(string topicName, Subscriber subscriber) =>
            GetTopic(topicName).Unsubscribe(subscriber);

      public void Publish(string topicName, string message) =>
            GetTopic(topicName).Publish(message);

      private Topic GetTopic(string topicName)
      {
            ArgumentException.ThrowIfNullOrWhiteSpace(topicName);
            return _topics.TryGetValue(topicName, out var topic)
                  ? topic
                  : throw new KeyNotFoundException($"Topic '{topicName}' does not exist.");
      }
}

public class Publisher(string name)
{
      public string Name { get; } = string.IsNullOrWhiteSpace(name)
            ? throw new ArgumentException("Publisher name is required.", nameof(name))
            : name;

      public void Publish(Broker broker, string topicName, string message)
      {
            ArgumentNullException.ThrowIfNull(broker);
            broker.Publish(topicName, message);
      }
}

public class Subscriber(string name)
{
      public string Name { get; } = string.IsNullOrWhiteSpace(name)
            ? throw new ArgumentException("Subscriber name is required.", nameof(name))
            : name;

      public void Handle(string message) =>
            Console.WriteLine($"{Name} received: {message}");
}

public class Topic(string topicName)
{
      private readonly HashSet<Subscriber> _subscribers = [];

      public Guid Id { get; } = Guid.NewGuid();
      public string Name { get; } = string.IsNullOrWhiteSpace(topicName)
            ? throw new ArgumentException("Topic name is required.", nameof(topicName))
            : topicName;

      public void Subscribe(Subscriber subscriber)
      {
            ArgumentNullException.ThrowIfNull(subscriber);
            _subscribers.Add(subscriber);
      }

      public void Unsubscribe(Subscriber subscriber)
      {
            ArgumentNullException.ThrowIfNull(subscriber);
            if (!_subscribers.Remove(subscriber))
                  throw new InvalidOperationException(
                        $"Subscriber '{subscriber.Name}' is not registered to topic '{Name}'.");
      }

      public void Publish(string message)
      {
            ArgumentNullException.ThrowIfNull(message);
            foreach (var subscriber in _subscribers.ToArray())
                  subscriber.Handle(message);
      }
}

public static class Program
{
      public static void Main()
      {
            var broker = new Broker();
            broker.CreateTopic("orders");

            var publisher = new Publisher("store");
            var subscriber = new Subscriber("order-monitor");

            broker.Subscribe("orders", subscriber);
            publisher.Publish(broker, "orders", "Order #42 created");
            broker.Unsubscribe("orders", subscriber);
      }
}