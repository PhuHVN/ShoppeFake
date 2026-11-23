using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppeFake.Infrastructure.Messaging
{
    public class MessagePublisher : IMessagePublisher
    {
        private readonly IConnection _connection;

        public MessagePublisher(IConnection connection)
        {
            _connection = connection;
        }

        public async Task PublishAsync<T>(T message, string exchange, string routingKey, CancellationToken cancellationToken = default)
        {
            await using var channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);
            var body = Encoding.UTF8.GetBytes(System.Text.Json.JsonSerializer.Serialize(message));
            var properties = new BasicProperties { Persistent = true, ContentType = "application/json" };
            await channel.BasicPublishAsync(exchange: exchange, routingKey: routingKey,mandatory: true ,basicProperties: properties, body: body, cancellationToken: cancellationToken);

        }
    }
}
