using System;

namespace AriaPrint.Entities
{
    public class UserSession
    {
        public Guid Id { get; set; }

        public int UserId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime LastActivityAt { get; set; }

        public DateTime ExpiresAt { get; set; }

        public string IpAddress { get; set; } = "";

        public string UserAgent { get; set; } = "";

        public DateTime? RevokedAt { get; set; }
    }
}
