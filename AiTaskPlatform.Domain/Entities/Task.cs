using AiTaskPlatform.Domain.Common;
using AiTaskPlatform.Domain.Enums;
using AiTaskPlatform.Domain.Events;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskStatus = AiTaskPlatform.Domain.Enums.TaskStatus;

namespace AiTaskPlatform.Domain.Entities
{
    public class Task : Entity
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public string Title { get; private set; } 
        public string Description { get; private set; } 
        public DateTime DeadLine { get; private set; }
        public TaskStatus Status {  get; private set; }
        public DateTime CreatedAt { get; private set; }
        private readonly List<SubTask> _subTasks = new();
        public IReadOnlyCollection<SubTask> SubTasks => _subTasks.AsReadOnly();

        private Task() { }
        public Task(Guid userid, string title, string description, DateTime deadline)
        {
            if (userid == Guid.Empty) {
                throw new ArgumentException("A Task-nak kötelező Userhez tartoznia!"); }
            if(string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("A cím nem lehet üres");
            }
        


            Id = Guid.NewGuid();
            UserId = userid;
            Title = title;
            Description = description;
            DeadLine = deadline;
            Status = TaskStatus.InProgress;
            CreatedAt = DateTime.UtcNow;

            AddDomainEvent(new TaskCreatedEvent(Id, UserId, Title));
        }
        public void AddSubTask(string title, bool iscompleted)
        {
            EnsureNotCompleted();

            var subTask = new SubTask(this.Id, title, iscompleted);
            _subTasks.Add(subTask);
        }

        public void UpdateSubTaskTitle(Guid subTaskId, string newTitle)
        {
            EnsureNotCompleted();
                
            var subTask = GetSubTaskOrThrow(subTaskId);
            subTask.UpdateTitle(newTitle);
        }

        public void ToggleSubTaskStatus(Guid subTaskId, bool isCompleted)
        {
            EnsureNotCompleted();

            var subTask = GetSubTaskOrThrow(subTaskId);
            if (isCompleted)
                subTask.MarkAsCompleted();
            else
                subTask.MarkAsUncompleted();
        }

        public void RemoveSubTask(Guid subTaskId)
        {
            EnsureNotCompleted();

            var subTask = GetSubTaskOrThrow(subTaskId);
            _subTasks.Remove(subTask);
        }

        private SubTask GetSubTaskOrThrow(Guid subTaskId)
        {
            var subTask = _subTasks.FirstOrDefault(s => s.Id == subTaskId);
            if (subTask == null)
                throw new ArgumentException("A megadott részfeladat nem található ehhez a feladathoz.");

            return subTask;
        }
        public void UpdateDetails(string newtitle, string  newdescription, DateTime newDeadLine)
        {
            EnsureNotCompleted();
            if (string.IsNullOrWhiteSpace(newtitle))
            {
                throw new ArgumentException("A cím nem lehet üres");
            }

            Title = newtitle;
            Description = newdescription;
            DeadLine = newDeadLine;
        }
        public void MarkAsInProgress()
        {
            EnsureNotCompleted();
            Status = TaskStatus.InProgress;
        }

        public void MarkAsCompleted()
        {
            EnsureNotCompleted();
            Status = TaskStatus.Completed;
        }

        private void EnsureNotCompleted()
        {
            if(Status == TaskStatus.Completed)
            {
                throw new InvalidOperationException("A Task már kész");
            }
        }
    }
}
