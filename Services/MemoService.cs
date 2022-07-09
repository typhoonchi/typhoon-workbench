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
            Memo model = new ();
            model.Title = entity.Title;
            model.Content = entity.Content;
            model.CreateDate = DateTime.Now;
            model.UpdateDate = DateTime.Now;
            _dbContext.Memo.Add(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<Memo>> GetAllAsync(PagingParameter parameter)
        {
            throw new NotImplementedException();
        }

        public Task<Memo> GetFirstOfDefaultAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<Memo> UpdateAsync(Memo entity)
        {
            try
            {
                var memo = await _dbContext.Memo.Where(t => t.Id == entity.Id).FirstOrDefaultAsync();

                memo.Title = entity.Title;
                memo.Content = entity.Content;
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
