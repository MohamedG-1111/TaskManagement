using MediatR;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Domain.Common.Results;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Errors;
using TaskManagement.Domain.Repositories;

namespace TaskManagement.Application.Features.Projects.Commands.UpdateProjectStatus;

public class UpdateProjectStatusCommandHandler
    : IRequestHandler<UpdateProjectStatusCommand, Result>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IDomainEventDispatcher domainEventDispatcher;

    public UpdateProjectStatusCommandHandler(IUnitOfWork unitOfWork,IDomainEventDispatcher domainEventDispatcher)
    {
        this.unitOfWork = unitOfWork;
        this.domainEventDispatcher = domainEventDispatcher;
    }

    public async Task<Result> Handle(UpdateProjectStatusCommand request, CancellationToken cancellationToken)
    {
        var project = await unitOfWork.ProjectRepository.GetByIdAsync(request.Id);

        if (project is null)
            return Result.Failure(ProjectErrors.NotFound);

        Result result = request.Status switch
        {
            ProjectStatus.Active =>
                project.Activate(),

            ProjectStatus.Completed =>
                project.Complete(
                    await unitOfWork.ProjectRepository
                        .HasIncompleteTasks(request.Id, cancellationToken)),

            ProjectStatus.Cancelled =>
                project.Cancel(),

            ProjectStatus.Archived =>
                project.Archive(),

            ProjectStatus.Planning => project.Reopen(),

            _ => Result.Failure(ProjectErrors.InvalidStatus)
        };

        if (result.IsFailure)
            return result;

          await unitOfWork.SaveChangesAsync(cancellationToken);
       
            await domainEventDispatcher.DispatchAsync(project.DomainEvents, cancellationToken);
            project.ClearDomainEvents();
      

        return Result.Success();
    }
}