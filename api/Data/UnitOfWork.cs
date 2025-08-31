using api.Data;
using api.Repositories;
using Microsoft.EntityFrameworkCore;

namespace api.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly DataContext _context;

    public ITodoRepository TodoRepository { get; }

    public UnitOfWork(DataContext context)
    {
        _context = context;
        TodoRepository = new TodoRepository(_context); 
    }

    public async Task<bool> Complete()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}