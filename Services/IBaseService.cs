using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Typhoon.Workbench.Common;

namespace Typhoon.Workbench.Services
{
    public interface IBaseService<TEntity> where TEntity : class
    {
        Task<TEntity> AddAsync(TEntity entity);

        Task<TEntity> UpdateAsync(TEntity entity);

        Task<TEntity> DeleteAsync(int id);

        Task<TEntity> ClearAsync();

        Task<TEntity> GetFirstOfDefaultAsync(int id);

        Task<List<TEntity>> GetAllAsync(PagingParameter parameter = null);
    }
}
