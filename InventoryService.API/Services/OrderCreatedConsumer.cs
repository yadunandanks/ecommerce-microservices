using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using InventoryService.API.Events;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace InventoryService.API.Services
{
    public class OrderCreatedConsumer :BackgroundService
    {
         protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory
        {
            HostName = "localhost"
        };
  var connection = factory.CreateConnection();
        var channel = connection.CreateModel();

 channel.QueueDeclare(
            queue: "order-created",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null);

            var consumer = new EventingBasicConsumer(channel);



consumer.Received += (sender, e) =>
        {
            var body = e.Body.ToArray();

            var json = Encoding.UTF8.GetString(body);

            var orderEvent =
                JsonSerializer.Deserialize<OrderCreatedEvent>(json);

            Console.WriteLine(
                $"Received Order: {orderEvent?.OrderId}");

            channel.BasicAck(
                deliveryTag: e.DeliveryTag,
                multiple: false);



        };
        channel.BasicConsume(
            queue: "order-created",
            autoAck: false,
            consumer: consumer);

        return Task.CompletedTask;


        }
    }
}