using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Typhoon.Workbench.Common;
using Typhoon.Workbench.Models;

namespace Typhoon.Workbench.Services
{
    public class ToDoService : IToDoService
    {
        private WorkbenchDbContext _dbContext { get; set; }   
        public ToDoService()
        {
            _dbContext = new();
        }
        public async Task<ToDo> AddAsync(ToDo entity)
        {
            ToDo model = new ToDo();
            model.Title = entity.Title;
            model.Content = entity.Content;
            model.CreateDate = DateTime.Now;
            model.UpdateDate = DateTime.Now;
            _dbContext.ToDo.Add(model);
            await _dbContext.SaveChangesAsync();
            return model;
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

        public async Task<Summary> SummaryAsync()
        {
            try
            {
                //待办事项结果
                var todos = await _dbContext.ToDo.ToListAsync();

                //备忘录结果
                //var memos = await work.GetRepository<Memo>().GetAllAsync(
                //    orderBy: source => source.OrderByDescending(t => t.CreateDate));

                Summary summary = new Summary();
                summary.Sum = todos.Count(); //汇总待办事项数量
                summary.CompletedCount = todos.Where(t => t.Status == 1).Count(); //统计完成数量
                summary.CompletedRatio = (summary.CompletedCount / (double)summary.Sum).ToString("0%"); //统计完成率
                //summary.MemoeCount = memos.Count();  //汇总备忘录数量
                //summary.ToDoList = new ObservableCollection<ToDoDto>(Mapper.Map<List<ToDoDto>>(todos.Where(t => t.Status == 0)));
                //summary.MemoList = new ObservableCollection<MemoDto>(Mapper.Map<List<MemoDto>>(memos));
                summary.ToDoList = new ObservableCollection<ToDo>(todos);
                return summary;
            }
            catch (Exception ex)
            {
                //return new ApiResponse(false, "");
                return null;
            }

        }

        public Task<ToDo> UpdateAsync(ToDo entity)
        {
            throw new NotImplementedException();
        }
    }
}
