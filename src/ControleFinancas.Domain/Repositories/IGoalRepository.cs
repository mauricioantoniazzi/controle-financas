using ControleFinancas.Domain.Entities;

namespace ControleFinancas.Domain.Repositories;

public interface IGoalRepository
{
    Task<Goal?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Goal>> GetAllAsync(bool onlyPending = false, CancellationToken cancellationToken = default);
    Task AddAsync(Goal goal, CancellationToken cancellationToken = default);
    void Update(Goal goal);
    void Delete(Goal goal);
}
