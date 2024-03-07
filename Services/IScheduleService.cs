using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Typhoon.Workbench.Common;
using Typhoon.Workbench.Models;

namespace Typhoon.Workbench.Services
{
    public interface IScheduleService:IBaseService<Schedule>
    {
        Task<List<Schedule>> GetAllFilterAsync(PagingParameter parameter,int status);

        Task<Summary> SummaryAsync();
        
    }
}
