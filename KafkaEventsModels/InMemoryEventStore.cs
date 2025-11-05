using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KafkaEventsModels
{
    public class InMemoryEventStore
    {
        private readonly ConcurrentBag<User> _users = new ConcurrentBag<User>();

        public void Add(User user) => _users.Add(user);
        public IEnumerable<User> GetAll(int limitUsers = 100) => _users.Take(limitUsers);
    }
}
