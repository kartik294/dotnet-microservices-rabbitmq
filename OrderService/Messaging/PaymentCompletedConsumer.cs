using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using OrderService.DTOs;

namespace OrderService.Messaging;

public class PaymentCompletedConsumer : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = "localhost",
            UserName = "guest",
            Password = "guest"
        };

        var connection = factory.CreateConnection();
        var channel = connection.CreateModel();

        channel.ExchangeDeclare(
            exchange: "payment.exchange",
            type: ExchangeType.Fanout
        );

        channel.QueueDeclare(
            queue: "order.payment.completed"
        );

        channel.QueueBind(
            queue: "order.payment.completed",
            exchange: "payment.exchange",
            routingKey: ""
        );

        var consumer = new EventingBasicConsumer(channel);

        consumer.Received += (sender, e) =>
        {
            var json = Encoding.UTF8.GetString(e.Body.ToArray());
            var payment =
                JsonSerializer.Deserialize<PaymentCompletedEvent>(json);

            Console.WriteLine(
                $"✅ Order {payment!.OrderId} paid successfully"
            );

            // 👉 YAHAN ORDER STATUS UPDATE KRO (DB)
        };

        channel.BasicConsume(
            queue: "order.payment.completed",
            autoAck: true,
            consumer: consumer
        );

        return Task.CompletedTask;
    }
}
