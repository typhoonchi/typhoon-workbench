using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Typhoon.Workbench.Common;
using Typhoon.Workbench.Models;

namespace Typhoon.Workbench.Services
{
    public class ToDoService : IToDoService
    {
        public Task<ToDo> AddAsync(ToDo entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<ToDo>> GetAllAsync(PagingParameter parameter)
        {
            throw new NotImplementedException();
        }

        public Task<List<ToDo>> GetAllFilterAsync(PagingParameter parameter, int status)
        {
            throw new NotImplementedException();
        }

        public Task<ToDo> GetFirstOfDefaultAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Summary> SummaryAsync()
        {
            throw new NotImplementedException();
        }

        public Task<ToDo> UpdateAsync(ToDo entity)
        {
            throw new NotImplementedException();
        }
    }
}
