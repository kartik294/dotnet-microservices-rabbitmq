using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace PaymentService.Messaging;

public class RabbitMqPublisher
{
    private readonly IConnection _connection;

    public RabbitMqPublisher()
    {
        var factory = new ConnectionFactory
        {
            HostName = "localhost",
            UserName = "guest",
            Password = "guest"
        };

        _connection = factory.CreateConnection();
    }

    public void Publish(object message)
    {
        using var channel = _connection.CreateModel();

        channel.ExchangeDeclare(
            exchange: "payment.exchange",
            type: ExchangeType.Fanout
        );

        var body = Encoding.UTF8.GetBytes(
            JsonSerializer.Serialize(message)
        );

        channel.BasicPublish(
            exchange: "payment.exchange",
            routingKey: "",
            body: body
        );
    }
}
