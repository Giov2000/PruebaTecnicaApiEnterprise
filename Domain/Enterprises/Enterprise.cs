using Domain.Codes;
using Domain.Primitives;

namespace Domain.Enterprises;

public sealed class Enterprise : AggregateRoot
{
    public Enterprise(string name, long? nit, long gln)
    {
        Name = name;
        Nit = nit;
        Gln = gln;
    }

    private Enterprise()
    {
        
    }

    public int Id { get; set; }
    public string Name { get; set; }
    public long? Nit { get; set; }
    public long Gln { get; set;  }

    public ICollection<Code> Codes { get; set; }

    public Enterprise UpdateEnterprise(string? name, long? nit, long? gln)
    {
        Name = name ?? Name;
        Nit = nit ?? Nit;
        Gln = gln ?? Gln;
        return this;
    }
}