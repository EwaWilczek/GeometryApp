using System;

namespace ResourceManager.Core.Models
{
    public class Resource
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // Equipment, Room, ProjectData
        public string Description { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
        public int? AssignedToUserId { get; set; }
        public User? AssignedToUser { get; set; }
        public DateTime LastModified { get; set; } = DateTime.UtcNow;
    }
}
