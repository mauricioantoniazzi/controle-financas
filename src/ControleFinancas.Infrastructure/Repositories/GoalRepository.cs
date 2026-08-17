using ControleFinancas.Domain.Entities;
using ControleFinancas.Domain.Repositories;
using ControleFinancas.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace ControleFinancas.Infrastructure.Repositories;

public class GoalRepository : IGoalRepository
{
    private readonly FinanceDbContext _context;

    public GoalRepository(FinanceDbContext context)
    {
        _context = context;
    }

    public async Task<Goal?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Goals.FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Goal>> GetAllAsync(bool onlyPending = false, CancellationToken cancellationToken = default)
    {
        return await _context.Goals
            .Where(g => !onlyPending || !g.IsCompleted)
            .OrderBy(g => g.TargetDate)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Goal goal, CancellationToken cancellationToken = default)
    {
        await _context.Goals.AddAsync(goal, cancellationToken);
    }

    public void Update(Goal goal)
    {
        _context.Goals.Update(goal);
    }

    public void Delete(Goal goal)
    {
        _context.Goals.Remove(goal);
    }
}
