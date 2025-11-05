using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KafkaEventsModels
{
    public class User
    {
        public string UserId { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; //login, logout
        public DateTime TimeStamp { get; set; } = DateTime.UtcNow;
        public object? Data { get; set; }
    }
}
