using System.Collections.Generic;
using System.Threading.Tasks;
using api.Entities;

namespace api.Repositories;

public interface ITodoRepository
{
    Task<IEnumerable<TodoItem>> GetByUserIdAsync(string userId);
    Task AddAsync(TodoItem todoItem);
    void Update(TodoItem todoItem);
    Task DeleteAsync(int id);
}