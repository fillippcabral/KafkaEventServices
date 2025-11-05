using KafkaEventServices;
using KafkaEventsModels;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace KafkaEventService.Controllers
{
    [ApiController]
    [Route("events")]
    public class UserEventsController : ControllerBase
    {

        private readonly KafkaProducerService _producer;
        private readonly InMemoryEventStore _eventStore;

        public UserEventsController(KafkaProducerService producer, InMemoryEventStore eventStore)
        {
            _producer = producer;
            _eventStore = eventStore;
        }

        [HttpGet]
        public IActionResult Get([FromQuery] int limitUsers = 100) {
            var messages = _eventStore.GetAll(limitUsers);

            return Ok(messages);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] User user)
        {
            if (string.IsNullOrEmpty(user.UserId) || string.IsNullOrEmpty(user.Type))
                return BadRequest("Missing required fields");

            user.TimeStamp = DateTime.UtcNow;

            await _producer.PublishAsync(user);

            return Accepted();
        }
    }
}
