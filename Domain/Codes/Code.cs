using Domain.Enterprises;
using Domain.Primitives;

namespace Domain.Codes;

public sealed class Code : AggregateRoot
{
    public Code(int ownerId, string name, string? description)
    {
        OwnerId = ownerId;
        Name = name;
        Description = description;
    }

    private Code()
    {
        
    }

    public int Id { get; set; }
    public int OwnerId { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }

    public Enterprise Enterprise { get; set; }

    public Code UpdateCode(int? ownerId, string? name, string? description)
    {
        OwnerId = ownerId ?? OwnerId;
        Name = name ?? Name;
        Description = description ?? Description;
        return this;
    }
}