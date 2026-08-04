using Microsoft.Identity.Client;
using TaskManagement.Application.Abstractions.Identity;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Entities.Projects.Events;
using TaskManagement.Infrastructure.Persistence.Context;

namespace TaskManagement.Infrastructure.EventsHandler.Project
{
    public class ProjectActivationHandler : IDomainEventHandler<ProjectActivated>
    {
        private readonly AppDbContext appDbContext;
        private readonly ICurrentUserService currentUser;

        public ProjectActivationHandler(AppDbContext appDbContext, ICurrentUserService currentUser)
        {
            this.appDbContext = appDbContext;
            this.currentUser = currentUser;
        }
        public async Task HandleAsync(ProjectActivated domainEvent, CancellationToken cancellationToken)
        {
            var aduitLog = new AduitLog()
            {
                Id = new Guid(),
                EntityId = domainEvent.ProjectId,
                EntityName = "Project",
                Action = "Activation",
                UserId = currentUser.UserId,

            };
            await appDbContext.Set<AduitLog>().AddAsync(aduitLog);
            await appDbContext.SaveChangesAsync();
        }
    }
}
