using AiTaskPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace AiTaskPlatform.Application.Interfaces
{
    public interface ISubTaskRepository
    {
        System.Threading.Tasks.Task AddAsync(SubTask subTask);
        Task<IEnumerable<SubTask>> GetByTaskIdAsync(Guid taskId);
    }
}
