using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OrderService.API.Events;

namespace OrderService.API.Services
{
    public interface IMessagePublisher
    {
        
         void Publish(OrderCreatedEvent message);
    }
}