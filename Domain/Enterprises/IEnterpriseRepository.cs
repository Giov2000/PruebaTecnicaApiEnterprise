namespace Domain.Enterprises;

public interface IEnterpriseRepository
{
    Task<List<Enterprise>> GetAll();
    Task<Enterprise?> GetByIdAsync(int id);
    Task<Enterprise?> GetByNitAsync(long nit);
    void Add(Enterprise enterprise);
    void Update(Enterprise enterprise);
}