using Confluent.Kafka;
using KafkaEventsModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace KafkaEventServices
{
    public class KafkaProducerService: IAsyncDisposable
    {
        private readonly IProducer<Null, string> _producer;
        private readonly string _topic;
        private readonly ILogger<KafkaProducerService> _logger;

        public KafkaProducerService(IConfiguration config, ILogger<KafkaProducerService> logger)
        {

            var kafkaConfig = new ProducerConfig
            {
                BootstrapServers = config["Kafka:BootstrapServers"]
            };

            _producer = new ProducerBuilder<Null, string>(kafkaConfig).Build();
            _topic = config["Kafka:Topic"]!;
            _logger = logger;
        }

        public async ValueTask DisposeAsync()
        {
            await Task.Run(() => _producer.Flush());
        }

        public async Task PublishAsync(User user) 
        {
            var json = JsonSerializer.Serialize(user);
            await _producer.ProduceAsync(_topic, new Message<Null, string> { Value = json } );
            _logger.LogInformation("Published event: {Event}", json);
        }
    }
}
