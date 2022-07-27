using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Typhoon.Workbench.Common.Extensions;
using Typhoon.Workbench.Models;
using Typhoon.Workbench.Services;

namespace Typhoon.Workbench.ViewModels
{
    public class SystemSettingViewModel : BindableBase
    {
        public SystemSettingViewModel(IToDoService todoService)
        {
            LoadCommand = new DelegateCommand(Load);
            BackupCommand = new DelegateCommand(Backup);
            ImportCommand = new DelegateCommand(Import);
            _todoService = todoService;
        }

        public DelegateCommand LoadCommand { get; set; }
        public DelegateCommand BackupCommand { get; set; }
        public DelegateCommand ImportCommand { get; set; }

        private IToDoService _todoService;
        private DataView _todoDataView;
        public DataView TodoDataView
        {
            get { return _todoDataView; }
            set { _todoDataView = value; RaisePropertyChanged(); }
        }

        private async void Load()
        {
            var todoList = await _todoService.GetAllAsync();
            List<TodoDto> todoDtos = new();
            foreach (var todo in todoList)
            {
                todoDtos.Add(new()
                {
                    Id = todo.Id,
                    Title = todo.Title,
                    Content = todo.Content,
                    Status = todo.Status,
                    EnableAlarm = todo.EnableAlarm,
                    CreateDate = todo.CreateDate,
                    UpdateDate = todo.UpdateDate,
                    PlannedDate = todo.PlannedDate,
                    CompletedDate = todo.CompletedDate
                });
            }
            TodoDataView = ExcelHelper.BuildDataTable<TodoDto>(todoDtos).DefaultView;
        }

        private async void Backup()
        {

        }

        private async void Import()
        {

        }
    }
}
