using System.Threading.Channels;
using AiTaskPlatform.Application.Interfaces;

namespace AiTaskPlatform.Infrastructure.Background
{
    public class BackgroundTaskQueue : IBackgroundTaskQueue
    {
        private readonly Channel<Guid> _queue;

        public BackgroundTaskQueue()
        {
            var options = new BoundedChannelOptions(100)
            {
                FullMode = BoundedChannelFullMode.Wait,
                SingleReader = true,
                SingleWriter = false
            };

            _queue = Channel.CreateBounded<Guid>(options);
        }

        public async ValueTask QueueBackgroundWorkItemAsync(
            Guid taskId,
            CancellationToken cancellationToken)
        {
            await _queue.Writer.WriteAsync(taskId, cancellationToken);
        }

        public async ValueTask<Guid> DequeueAsync(
            CancellationToken cancellationToken)
        {
            return await _queue.Reader.ReadAsync(cancellationToken);
        }
    }
}
