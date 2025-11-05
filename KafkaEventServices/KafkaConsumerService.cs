using Confluent.Kafka;
using KafkaEventsModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System.Text.Json;

namespace KafkaEventServices
{
    public class KafkaConsumerService : BackgroundService
    {

        private readonly InMemoryEventStore _eventStore;
        private readonly IConfiguration _config;

        public KafkaConsumerService(InMemoryEventStore eventStore, IConfiguration config)
        {
            _eventStore = eventStore;
            _config = config;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {

            var consumerConfig = new ConsumerConfig
            {
                BootstrapServers = _config["Kafka:BootstrapServers"],
                GroupId = "event-service-group",
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = true
            };

            using var consumer = new ConsumerBuilder<Ignore, string>(consumerConfig).Build();
            consumer.Subscribe(_config["Kafka:Topic"]);

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    var result = consumer.Consume(stoppingToken);
                    var userMessage = JsonSerializer.Deserialize<User>(result.Message.Value);

                    if (userMessage != null)
                    {
                        _eventStore.Add(userMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get the message: {ex.Message}");
            }

            finally {
                consumer.Close();
            }

            return Task.CompletedTask;
        }
    }
}
