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
        public SystemSettingViewModel(IToDoService todoService,IMemoService memoService)
        {
            LoadCommand = new DelegateCommand(Load);
            BackupCommand = new DelegateCommand(Backup);
            ImportCommand = new DelegateCommand(Import);
            _todoService = todoService;
            _memoService = memoService;
            TodoDtoList = new();
            MemoDtoList = new();
        }

        public DelegateCommand LoadCommand { get; set; }
        public DelegateCommand BackupCommand { get; set; }
        public DelegateCommand ImportCommand { get; set; }

        private IToDoService _todoService;
        private IMemoService _memoService;
        private DataView _todoDataView;
        private DataView _memoDataView;
        public DataView TodoDataView
        {
            get { return _todoDataView; }
            set { SetProperty(ref _todoDataView, value); }
        }
        public DataView MemoDataView
        {
            get { return _memoDataView; }
            set { SetProperty(ref _memoDataView, value); }
        }
        private ObservableCollection<ScheduleDto> _todoDtoList;
        public ObservableCollection<ScheduleDto> TodoDtoList
        {
            get { return _todoDtoList; }
            set { _todoDtoList = value; RaisePropertyChanged(); }
        }

        private ObservableCollection<MemoDto> _memoDtoList;
        public ObservableCollection<MemoDto> MemoDtoList
        {
            get { return _memoDtoList; }
            set { _memoDtoList = value; RaisePropertyChanged(); }
        }

        private async void Load()
        {
            TodoDtoList.Clear();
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

            MemoDtoList.Clear();
            var memoList = await _memoService.GetAllAsync();
            foreach (var memo in memoList)
            {
                MemoDtoList.Add(new()
                {
                    Id = memo.Id,
                    Title = memo.Title,
                    Content = memo.Content,
                    CreateDate = memo.CreateDate,
                    UpdateDate = memo.UpdateDate,
                });
            }
        }

        private async void Backup()
        {
            var todoList = await _todoService.GetAllAsync();
            List<ScheduleDto> todoDtos = new();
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

            XmlSerializer todoSerializer = new(typeof(List<ScheduleDto>));
            try
            {
                using System.IO.FileStream stream = new("todo.xml", System.IO.FileMode.Create);
                todoSerializer.Serialize(stream, todoDtos);
            }
            catch (Exception)
            {

            }

            var memoList = await _memoService.GetAllAsync();
            List<MemoDto> memoDtos = new();
            foreach (var memo in memoList)
            {
                memoDtos.Add(new()
                {
                    Id = memo.Id,
                    Title = memo.Title,
                    Content = memo.Content,
                    CreateDate = memo.CreateDate,
                    UpdateDate = memo.UpdateDate,
                });
            }

            XmlSerializer memoSerializer = new(typeof(List<MemoDto>));
            try
            {
                using System.IO.FileStream stream = new("memo.xml", System.IO.FileMode.Create);
                memoSerializer.Serialize(stream, memoDtos);
            }
            catch (Exception)
            {

            }
        }

        private async void Import()
        {
            List<ScheduleDto> todoDtos = new();
            XmlSerializer todoSerializer = new(typeof(List<ScheduleDto>));
            try
            {
                using System.IO.FileStream stream = new("todo.xml", System.IO.FileMode.Open);
                todoDtos = (List<ScheduleDto>)todoSerializer.Deserialize(stream);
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

            List<MemoDto> memoDtos = new();
            XmlSerializer memoSerializer = new(typeof(List<MemoDto>));
            try
            {
                using System.IO.FileStream stream = new("memo.xml", System.IO.FileMode.Open);
                memoDtos = (List<MemoDto>)memoSerializer.Deserialize(stream);
            }
            catch (Exception)
            {

            }
            await _memoService.ClearAsync();
            foreach (var memo in memoDtos)
            {
                await _memoService.AddAsync(new()
                {
                    Title = memo.Title,
                    Content = memo.Content,
                    CreateDate = memo.CreateDate,
                    UpdateDate = memo.UpdateDate,
                });
            }
        }
    }
}
