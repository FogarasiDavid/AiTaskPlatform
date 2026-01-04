using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiTaskPlatform.Domain.Entities
{
    public class SubTask
    {
        public Guid Id { get; private set; }
        public Guid TaskId { get; private set; }
        public string Title { get; private set; }
        public bool IsCompleted { get; private set; }

        private SubTask() { }
        public SubTask(Guid taskId, string title, bool isCompleted)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("A részfeladat címe nem lehet üres.");

            Id = Guid.NewGuid();
            TaskId = taskId;
            Title = title;
            IsCompleted = false;
        }
        internal void UpdateTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("A részfeladat címe nem lehet üres.");
            Title = title;
        }

        internal void MarkAsCompleted() => IsCompleted = true;
        internal void MarkAsUncompleted() => IsCompleted = false;
    }
}
