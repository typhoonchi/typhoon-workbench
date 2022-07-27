using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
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
            TodoDtoList = new();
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
        private ObservableCollection<TodoDto> _todoDtoList;
        public ObservableCollection<TodoDto> TodoDtoList
        {
            get { return _todoDtoList; }
            set { _todoDtoList = value; RaisePropertyChanged(); }
        }

        private async void Load()
        {
            TodoDtoList.Clear();
            TodoDtoList = new();
            var todoList = await _todoService.GetAllAsync();
            foreach (var todo in todoList)
            {
                TodoDtoList.Add(new()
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
        }

        private async void Backup()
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

            XmlSerializer serializer = new(typeof(List<TodoDto>));
            try
            {
                using System.IO.FileStream stream = new("todo.xml", System.IO.FileMode.Create);
                serializer.Serialize(stream, todoDtos);
            }
            catch (Exception)
            {

            }
        }

        private async void Import()
        {
            List<TodoDto> todoDtos = new();
            XmlSerializer serializer = new(typeof(List<TodoDto>));
            try
            {
                using System.IO.FileStream stream = new("todo.xml", System.IO.FileMode.Open);
                todoDtos = (List<TodoDto>)serializer.Deserialize(stream);
            }
            catch (Exception)
            {

            }
            await _todoService.ClearAsync();
            foreach (var todo in todoDtos)
            {
                await _todoService.AddAsync(new()
                {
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
        }
    }
}
