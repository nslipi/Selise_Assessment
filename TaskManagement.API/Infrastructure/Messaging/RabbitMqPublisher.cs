
using Microsoft.EntityFrameworkCore.Metadata;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;
using TaskManagement.API.Domain.Events;

namespace TaskManagement.API.Infrastructure.Messaging
{
    public class RabbitMqPublisher : IDisposable
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;

        public RabbitMqPublisher()
        {
            var factory = new ConnectionFactory() { HostName = "localhost" };
            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            // Declare exchange to publish events
            _channel.ExchangeDeclare(exchange: "task_events", type: ExchangeType.Fanout);
        }

        public void PublishTaskEvent(TaskEvent taskEvent)
        {
            var message = JsonSerializer.Serialize(taskEvent);
            var body = Encoding.UTF8.GetBytes(message);

            _channel.BasicPublish(exchange: "task_events",
                                  routingKey: "",
                                  basicProperties: null,
                                  body: body);
        }

        public void Dispose()
        {
            _channel?.Close();
            _connection?.Close();
        }
    }
}
