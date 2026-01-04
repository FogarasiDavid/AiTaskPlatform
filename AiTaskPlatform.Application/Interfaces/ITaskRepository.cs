using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainEntity = AiTaskPlatform.Domain.Entities.Task;


namespace AiTaskPlatform.Application.Interfaces
{
    public interface ITaskRepository
    {
        Task<Guid> AddAsync(DomainEntity task);
        Task<DomainEntity?> GetByIdAsync(Guid id);
        Task<IEnumerable<DomainEntity>> GetByUserAsync(Guid userId);
        System.Threading.Tasks.Task UpdateAsync(DomainEntity task);
    }
}
