using ControleFinancas.Domain.Entities;
using ControleFinancas.Domain.Repositories;
using ControleFinancas.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace ControleFinancas.Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly FinanceDbContext _context;

    public AccountRepository(FinanceDbContext context)
    {
        _context = context;
    }

    public async Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Accounts.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Account>> GetAllAsync(bool onlyActive = true, CancellationToken cancellationToken = default)
    {
        return await _context.Accounts
            .Where(a => !onlyActive || a.IsActive)
            .OrderBy(a => a.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Account account, CancellationToken cancellationToken = default)
    {
        await _context.Accounts.AddAsync(account, cancellationToken);
    }

    public void Update(Account account)
    {
        _context.Accounts.Update(account);
    }

    public void Delete(Account account)
    {
        _context.Accounts.Remove(account);
    }
}
