namespace Domain.Enterprises;

public interface IEnterpriseRepository
{
    Task<List<Enterprise>> GetAll();
    Task<Enterprise?> GetByIdAsync(int id);
    void Add(Enterprise enterprise);
    void Update(Enterprise enterprise);
}