using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Domain.Common.Events;

namespace TaskManagement.Domain.Entities.Projects.Events
{
    public class ProjectActivated:DomainEvent
    {
        public Guid ProjectId { get; set; }
        public string ProjectName { get; set; } = null!;
        public ProjectActivated(Guid projectId,string name)
        {
            ProjectId = projectId;
            ProjectName = name;
        }
    }
}
