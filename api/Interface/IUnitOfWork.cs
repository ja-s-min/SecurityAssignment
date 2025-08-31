using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Repositories;

namespace api.Data;

public interface IUnitOfWork
{
    ITodoRepository TodoRepository { get; }
    Task<bool> Complete();
}