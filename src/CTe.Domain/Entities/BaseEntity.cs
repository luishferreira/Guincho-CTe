using CTe.Domain.Interfaces;

namespace CTe.Domain.Entities
{
    public abstract class BaseEntity : IAuditable
    {
        public int Id { get; init; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
