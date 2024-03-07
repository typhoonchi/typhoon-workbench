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
    public class ScheduleService : IScheduleService
    {
        private readonly WorkbenchDbContext _dbContext;
        public ScheduleService()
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
                var schedule = await _dbContext.Schedule.Where(t => t.Id == id).FirstOrDefaultAsync();
                _dbContext.Schedule.Remove(schedule);
                if (await _dbContext.SaveChangesAsync() > 0)
                    return schedule;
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
                var schedule = await _dbContext.Schedule.FirstOrDefaultAsync();
                _dbContext.Schedule.RemoveRange(_dbContext.Schedule);
                if (await _dbContext.SaveChangesAsync() > 0)
                    return schedule;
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
            var schedule = await GetAllAsync(parameter);
            if (status >= 0)
            {
                return schedule.Where(t => t.Status == status).ToList();
            }

            return schedule;
        }

        public async Task<Schedule> GetFirstOfDefaultAsync(int id)
        {
            try
            {
                var schedule = await _dbContext.Schedule.Where(t => t.Id == id).FirstOrDefaultAsync();
                return schedule;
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
                var schedules = await _dbContext.Schedule.Where(t => t.Status == 0).ToListAsync();
                var memos = await _dbContext.Memo.ToListAsync();

                //备忘录结果
                //var _memos = await work.GetRepository<Memo>().GetAllAsync(
                //    orderBy: source => source.OrderByDescending(t => t.CreateDate));

                Summary summary = new Summary();
                summary.Sum = schedules.Count(); //汇总待办事项数量
                summary.CompletedCount = schedules.Where(t => t.Status == 1).Count(); //统计完成数量
                summary.CompletedRatio = (summary.CompletedCount / (double)summary.Sum).ToString("0%"); //统计完成率
                summary.MemoCount = memos.Count;  //汇总备忘录数量
                summary.ScheduleList = new ObservableCollection<Schedule>(schedules);
                summary.MemoList = new ObservableCollection<Memo>(memos.Where(t => t.Status == 0).ToList());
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
                var schedule = await _dbContext.Schedule.Where(t => t.Id == entity.Id).FirstOrDefaultAsync();

                schedule.Title = entity.Title;
                schedule.Content = entity.Content;
                schedule.Status = entity.Status;
                schedule.UpdateDate = DateTime.Now;
                schedule.PlannedDate = entity.PlannedDate;
                schedule.CompletedDate =entity.CompletedDate;
                schedule.EnableAlarm = entity.EnableAlarm;

                if (await _dbContext.SaveChangesAsync() > 0)
                    return schedule;
                return null;
            }
            catch (Exception /*ex*/)
            {
                return null;
            }
        }
    }
}
