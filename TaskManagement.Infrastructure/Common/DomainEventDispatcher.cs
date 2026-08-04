using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Domain.Common.Events;

namespace TaskManagement.Infrastructure.Common
{
    public class DomainEventDispatcher : IDomainEventDispatcher
    {
        private readonly IServiceProvider _serviceProvider;

        public DomainEventDispatcher(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task DispatchAsync(IEnumerable<DomainEvent> domainEvents, CancellationToken ct)
        {
            foreach (var domainEvent in domainEvents)
            {
                var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(domainEvent.GetType());
                var handlers = _serviceProvider.GetServices(handlerType);

                foreach (var handler in handlers)
                {
                    if (handler is null)
                        continue;

                    var method = handlerType.GetMethod(nameof(IDomainEventHandler<DomainEvent>.HandleAsync))!;
                    await (Task)method.Invoke(handler, new object[] { domainEvent, ct })!;
                }
            }
        }
    }
}
