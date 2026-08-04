using Microsoft.Identity.Client;
using TaskManagement.Application.Abstractions.Identity;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Entities.Projects.Events;
using TaskManagement.Infrastructure.Persistence.Context;

namespace TaskManagement.Infrastructure.EventsHandler.Project
{
    public class ProjectCreatedHandler : IDomainEventHandler<ProjectCreated>
    {
        private readonly AppDbContext appDbContext;
        private readonly ICurrentUserService currentUser;

        public ProjectCreatedHandler(AppDbContext appDbContext,ICurrentUserService currentUser)
        {
            this.appDbContext = appDbContext;
            this.currentUser = currentUser;
        }
        public async Task HandleAsync(ProjectCreated domainEvent, CancellationToken cancellationToken)
        {
            var aduitLog = new AduitLog()
            {
                Id = new Guid(),
                EntityId=domainEvent.ProjectId,
                EntityName="Project",
                Action="Creation",
                UserId= currentUser.UserId,

            };
            await appDbContext.Set<AduitLog>().AddAsync(aduitLog);
            await appDbContext.SaveChangesAsync();
        }
    }
}
