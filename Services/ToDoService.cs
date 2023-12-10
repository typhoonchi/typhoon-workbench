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
        public async Task<Schedule> AddAsync(Schedule entity)
        {
            Schedule model = new Schedule();
            model.Title = entity.Title;
            model.Content = entity.Content;
            model.Status = entity.Status;
            model.CreateDate = entity.CreateDate == DateTime.MinValue? DateTime.Now: entity.CreateDate;
            model.UpdateDate = entity.UpdateDate == DateTime.MinValue ? DateTime.Now : entity.UpdateDate;
            model.PlannedDate = entity.PlannedDate;
            model.CompletedDate = entity.CompletedDate;
            model.EnableAlarm = entity.EnableAlarm;
            _dbContext.Schedule.Add(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<Schedule> DeleteAsync(int id)
        {
            try
            {
                var toDo = await _dbContext.Schedule.Where(t => t.Id == id).FirstOrDefaultAsync();
                _dbContext.Schedule.Remove(toDo);
                if (await _dbContext.SaveChangesAsync() > 0)
                    return toDo;
                return null;
            }
            catch (Exception /*ex*/)
            {
                return null;
            }

        }

        public async Task<Schedule> ClearAsync()
        {
            try
            {
                var toDo = await _dbContext.Schedule.FirstOrDefaultAsync();
                _dbContext.Schedule.RemoveRange(_dbContext.Schedule);
                if (await _dbContext.SaveChangesAsync() > 0)
                    return toDo;
                return null;
            }
            catch (Exception /*ex*/)
            {
                return null;
            }

        }

        public async Task<List<Schedule>> GetAllAsync(PagingParameter parameter = null)
        {
            try
            {
                if (string.IsNullOrEmpty(parameter?.Search))
                {
                    return await _dbContext.Schedule.ToListAsync();
                }
                else
                {
                    return await _dbContext.Schedule.Where(t => t.Title.Contains(parameter.Search)).ToListAsync();
                }
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<Schedule>> GetAllFilterAsync(PagingParameter parameter, int status)
        {
            var toDos = await GetAllAsync(parameter);
            if (status >= 0)
            {
                return toDos.Where(t => t.Status == status).ToList();
            }

            return toDos;
        }

        public async Task<Schedule> GetFirstOfDefaultAsync(int id)
        {
            try
            {
                var toDo = await _dbContext.Schedule.Where(t => t.Id == id).FirstOrDefaultAsync();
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
                var todos = await _dbContext.Schedule.Where(t => t.Status == 0).ToListAsync();
                var memos = await _dbContext.Memo.ToListAsync();

                //备忘录结果
                //var _memos = await work.GetRepository<Memo>().GetAllAsync(
                //    orderBy: source => source.OrderByDescending(t => t.CreateDate));

                Summary summary = new Summary();
                summary.Sum = todos.Count(); //汇总待办事项数量
                summary.CompletedCount = todos.Where(t => t.Status == 1).Count(); //统计完成数量
                summary.CompletedRatio = (summary.CompletedCount / (double)summary.Sum).ToString("0%"); //统计完成率
                summary.MemoCount = memos.Count;  //汇总备忘录数量
                summary.ToDoList = new ObservableCollection<Schedule>(todos);
                summary.MemoList = new ObservableCollection<Memo>(memos);
                return summary;
            }
            catch (Exception /*ex*/)
            {
                //return new ApiResponse(false, "");
                return null;
            }

        }

        public async Task<Schedule> UpdateAsync(Schedule entity)
        {
            try
            {
                var toDo = await _dbContext.Schedule.Where(t => t.Id == entity.Id).FirstOrDefaultAsync();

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
