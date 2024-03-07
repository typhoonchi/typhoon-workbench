using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Typhoon.Workbench.Common;
using Typhoon.Workbench.Models;

namespace Typhoon.Workbench.Services
{
    public class MemoService : IMemoService
    {
        private WorkbenchDbContext _dbContext { get; set; }
        public MemoService()
        {
            _dbContext = new();
        }
        public async Task<Memo> AddAsync(Memo entity)
        {
            Memo model = new();
            model.Title = entity.Title;
            model.Content = entity.Content;
            model.Status = entity.Status;
            model.CreateDate = model.CreateDate == DateTime.MinValue ? DateTime.Now : entity.CreateDate;
            model.UpdateDate = model.UpdateDate == DateTime.MinValue ? DateTime.Now : entity.UpdateDate;
            _dbContext.Memo.Add(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<Memo> DeleteAsync(int id)
        {
            try
            {
                var memo = await _dbContext.Memo.Where(t => t.Id == id).FirstOrDefaultAsync();
                _dbContext.Memo.Remove(memo);
                if (await _dbContext.SaveChangesAsync() > 0)
                    return memo;
                return null;
            }
            catch (Exception /*ex*/)
            {
                return null;
            }
        }

        public async Task<Memo> ClearAsync()
        {
            try
            {
                var memo = await _dbContext.Memo.FirstOrDefaultAsync();
                _dbContext.Memo.RemoveRange(_dbContext.Memo);
                if (await _dbContext.SaveChangesAsync() > 0)
                    return memo;
                return null;
            }
            catch (Exception /*ex*/)
            {
                return null;
            }
        }

        public async Task<List<Memo>> GetAllAsync(PagingParameter parameter)
        {
            try
            {
                if (string.IsNullOrEmpty(parameter?.Search))
                {
                    return await _dbContext.Memo.ToListAsync();
                }
                else
                {
                    return await _dbContext.Memo.Where(t => t.Title.Contains(parameter.Search)).ToListAsync();
                }
            }
            catch
            {
                return null;
            }
        }

        public async Task<Memo> GetFirstOfDefaultAsync(int id)
        {
            try
            {
                var memo = await _dbContext.Memo.Where(t => t.Id == id).FirstOrDefaultAsync();
                return memo;
            }
            catch
            {
                return null;
            }
        }

        public async Task<Memo> UpdateAsync(Memo entity)
        {
            try
            {
                var memo = await _dbContext.Memo.Where(t => t.Id == entity.Id).FirstOrDefaultAsync();

                memo.Title = entity.Title;
                memo.Content = entity.Content;
                memo.Status = entity.Status;
                memo.UpdateDate = DateTime.Now;

                if (await _dbContext.SaveChangesAsync() > 0)
                    return memo;
                return null;
            }
            catch (Exception /*ex*/)
            {
                return null;
            }
        }
    }
}
