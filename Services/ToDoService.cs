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
        private readonly WorkbenchDbContext _dbContext;
        public ToDoService()
        {
            _dbContext = new();
        }
        public async Task<ToDo> AddAsync(ToDo entity)
        {
            ToDo model = new ToDo();
            model.Title = entity.Title;
            model.Content = entity.Content;
            model.Status = entity.Status;
            model.CreateDate = entity.CreateDate == DateTime.MinValue? DateTime.Now: entity.CreateDate;
            model.UpdateDate = entity.UpdateDate == DateTime.MinValue ? DateTime.Now : entity.UpdateDate;
            model.PlannedDate = entity.PlannedDate;
            model.CompletedDate = entity.CompletedDate;
            model.EnableAlarm = entity.EnableAlarm;
            _dbContext.ToDo.Add(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<ToDo> DeleteAsync(int id)
        {
            try
            {
                var toDo = await _dbContext.ToDo.Where(t => t.Id == id).FirstOrDefaultAsync();
                _dbContext.ToDo.Remove(toDo);
                if (await _dbContext.SaveChangesAsync() > 0)
                    return toDo;
                return null;
            }
            catch (Exception /*ex*/)
            {
                return null;
            }

        }

        public async Task<ToDo> ClearAsync()
        {
            try
            {
                var toDo = await _dbContext.ToDo.FirstOrDefaultAsync();
                _dbContext.ToDo.RemoveRange(_dbContext.ToDo);
                if (await _dbContext.SaveChangesAsync() > 0)
                    return toDo;
                return null;
            }
            catch (Exception /*ex*/)
            {
                return null;
            }

        }

        public async Task<List<ToDo>> GetAllAsync(PagingParameter parameter = null)
        {
            try
            {
                if (string.IsNullOrEmpty(parameter?.Search))
                {
                    return await _dbContext.ToDo.ToListAsync();
                }
                else
                {
                    return await _dbContext.ToDo.Where(t => t.Title.Contains(parameter.Search)).ToListAsync();
                }
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<ToDo>> GetAllFilterAsync(PagingParameter parameter, int status)
        {
            var toDos = await GetAllAsync(parameter);
            if (status >= 0)
            {
                return toDos.Where(t => t.Status == status).ToList();
            }

            return toDos;
        }

        public async Task<ToDo> GetFirstOfDefaultAsync(int id)
        {
            try
            {
                var toDo = await _dbContext.ToDo.Where(t => t.Id == id).FirstOrDefaultAsync();
                return toDo;
            }
            catch
            {
                return null;
            }
        }

        public async Task<Summary> SummaryAsync()
        {
            try
            {
                //待办事项结果
                var todos = await _dbContext.ToDo.Where(t => t.Status == 0).ToListAsync();
                var memos = await _dbContext.Memo.ToListAsync();

                //备忘录结果
                //var _memos = await work.GetRepository<Memo>().GetAllAsync(
                //    orderBy: source => source.OrderByDescending(t => t.CreateDate));

                Summary summary = new Summary();
                summary.Sum = todos.Count(); //汇总待办事项数量
                summary.CompletedCount = todos.Where(t => t.Status == 1).Count(); //统计完成数量
                summary.CompletedRatio = (summary.CompletedCount / (double)summary.Sum).ToString("0%"); //统计完成率
                summary.MemoCount = memos.Count;  //汇总备忘录数量
                summary.ToDoList = new ObservableCollection<ToDo>(todos);
                summary.MemoList = new ObservableCollection<Memo>(memos);
                return summary;
            }
            catch (Exception /*ex*/)
            {
                //return new ApiResponse(false, "");
                return null;
            }

        }

        public async Task<ToDo> UpdateAsync(ToDo entity)
        {
            try
            {
                var toDo = await _dbContext.ToDo.Where(t => t.Id == entity.Id).FirstOrDefaultAsync();

                toDo.Title = entity.Title;
                toDo.Content = entity.Content;
                toDo.Status = entity.Status;
                toDo.UpdateDate = DateTime.Now;
                toDo.PlannedDate = entity.PlannedDate;
                toDo.CompletedDate =entity.CompletedDate;
                toDo.EnableAlarm = entity.EnableAlarm;

                if (await _dbContext.SaveChangesAsync() > 0)
                    return toDo;
                return null;
            }
            catch (Exception /*ex*/)
            {
                return null;
            }
        }
    }
}
