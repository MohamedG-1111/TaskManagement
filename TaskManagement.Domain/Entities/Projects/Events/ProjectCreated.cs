using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Domain.Common.Events;

namespace TaskManagement.Domain.Entities.Projects.Events
{
    public class ProjectCreated: DomainEvent
    {
        public Guid ProjectId { get; set; }
        public string Name { get; set; } = null!;
        public ProjectCreated(Guid projectId, string name)
        {
            ProjectId = projectId;
            Name = name;
        }
    }
}
