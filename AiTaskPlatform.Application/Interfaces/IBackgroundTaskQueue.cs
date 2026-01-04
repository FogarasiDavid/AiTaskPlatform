using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiTaskPlatform.Application.Interfaces 
{
    public interface IBackgroundTaskQueue
    {
        ValueTask QueueBackgroundWorkItemAsync(Guid taskId, CancellationToken cancellationToken);
        ValueTask<Guid> DequeueAsync(CancellationToken cancellationToken);
    }

}