using AiTaskPlatform.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiTaskPlatform.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public Email Email { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private User() { }
        public User(Email email)
        {
            Id = Guid.NewGuid();
            Email = email;
            CreatedAt = DateTime.UtcNow;
        }

    }
}
