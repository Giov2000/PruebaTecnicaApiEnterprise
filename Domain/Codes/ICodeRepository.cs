namespace Domain.Codes;

public interface ICodeRepository
{
    Task<List<Code>> GetAll();
    Task<Code?> GetByIdAsync(int id);
    Task<List<Code>> GetAllByOwnerId(int ownerId);
    void Add(Code code);
    void Update(Code code);
}