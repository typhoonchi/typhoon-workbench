using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Typhoon.Workbench.Common;

namespace Typhoon.Workbench.Services
{
    public class BaseService<TEntity> : IBaseService<TEntity> where TEntity : class
    {
        public Task<TEntity> AddAsync(TEntity entity)
        {
            throw new NotImplementedException();
        }

        public Task<TEntity> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<TEntity> ClearAsync()
        {
            throw new NotImplementedException();
        }
        public Task<List<TEntity>> GetAllAsync(PagingParameter parameter)
        {
            throw new NotImplementedException();
        }

        public Task<TEntity> GetFirstOfDefaultAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<TEntity> UpdateAsync(TEntity entity)
        {
            throw new NotImplementedException();
        }
    }
}
