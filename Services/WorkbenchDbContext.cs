using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Typhoon.Workbench.Models;

namespace Typhoon.Workbench.Services
{
    public class WorkbenchDbContext:DbContext
    {
        public DbSet<Schedule> Schedule { get; set; }
        public DbSet<Memo> Memo { get; set; }
        public string LocalDbPath { get; }

        public WorkbenchDbContext()
        {
            LocalDbPath = System.IO.Path.Join(System.Environment.CurrentDirectory,"workbench.db");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlite($"Data Source = workbench.db");
    }
}
