using AiTaskPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiTaskPlatform.Application.Interfaces
{
    public interface INotificationRepository
    {
        System.Threading.Tasks.Task AddAsync(Notification notification);
        Task<IEnumerable<Notification>> GetUnreadByUserAsync(Guid userId);
    }
}
