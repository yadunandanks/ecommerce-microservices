using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using OrderService.API.Events;
using RabbitMQ.Client;

namespace OrderService.API.Services
{

    public class RabbitMqPublisher: IMessagePublisher
    {

public void Publish(OrderCreatedEvent message)
    {
       var factory = new ConnectionFactory()
        {
            HostName = "localhost"
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.QueueDeclare(
            queue: "order-created",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null);
             var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);
       
       channel.BasicPublish(
            exchange: "",
            routingKey: "order-created",
            basicProperties: null,
            body: body);
            Console.WriteLine($"Published Order {message.OrderId}");
    }
        
    }
}