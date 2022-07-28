using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Typhoon.Workbench.Common;
using Typhoon.Workbench.Models;

namespace Typhoon.Workbench.Services
{
    public interface IToDoService:IBaseService<ToDo>
    {
        Task<List<ToDo>> GetAllFilterAsync(PagingParameter parameter,int status);

        Task<Summary> SummaryAsync();
        
    }
}
