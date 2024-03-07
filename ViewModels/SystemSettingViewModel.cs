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
        public SystemSettingViewModel(IScheduleService scheduleService,IMemoService memoService)
        {
            LoadCommand = new DelegateCommand(Load);
            BackupCommand = new DelegateCommand(Backup);
            ImportCommand = new DelegateCommand(Import);
            _scheduleService = scheduleService;
            _memoService = memoService;
            ScheduleDtoList = new();
            MemoDtoList = new();
        }

        public DelegateCommand LoadCommand { get; set; }
        public DelegateCommand BackupCommand { get; set; }
        public DelegateCommand ImportCommand { get; set; }

        private IScheduleService _scheduleService;
        private IMemoService _memoService;
        private DataView _scheduleDataView;
        private DataView _memoDataView;
        public DataView ScheduleDataView
        {
            get { return _scheduleDataView; }
            set { SetProperty(ref _scheduleDataView, value); }
        }
        public DataView MemoDataView
        {
            get { return _memoDataView; }
            set { SetProperty(ref _memoDataView, value); }
        }
        private ObservableCollection<ScheduleDto> _scheduleDtoList;
        public ObservableCollection<ScheduleDto> ScheduleDtoList
        {
            get { return _scheduleDtoList; }
            set { _scheduleDtoList = value; RaisePropertyChanged(); }
        }

        private ObservableCollection<MemoDto> _memoDtoList;
        public ObservableCollection<MemoDto> MemoDtoList
        {
            get { return _memoDtoList; }
            set { _memoDtoList = value; RaisePropertyChanged(); }
        }

        private async void Load()
        {
            ScheduleDtoList.Clear();
            var scheduleList = await _scheduleService.GetAllAsync();
            foreach (var schedule in scheduleList)
            {
                ScheduleDtoList.Add(new()
                {
                    Id = schedule.Id,
                    Title = schedule.Title,
                    Content = schedule.Content,
                    Status = schedule.Status,
                    EnableAlarm = schedule.EnableAlarm,
                    CreateDate = schedule.CreateDate,
                    UpdateDate = schedule.UpdateDate,
                    PlannedDate = schedule.PlannedDate,
                    CompletedDate = schedule.CompletedDate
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
                    Status = memo.Status,
                    CreateDate = memo.CreateDate,
                    UpdateDate = memo.UpdateDate,
                });
            }
        }

        private async void Backup()
        {
            var scheduleList = await _scheduleService.GetAllAsync();
            List<ScheduleDto> scheduleDtos = new();
            foreach (var schedule in scheduleList)
            {
                scheduleDtos.Add(new()
                {
                    Id = schedule.Id,
                    Title = schedule.Title,
                    Content = schedule.Content,
                    Status = schedule.Status,
                    EnableAlarm = schedule.EnableAlarm,
                    CreateDate = schedule.CreateDate,
                    UpdateDate = schedule.UpdateDate,
                    PlannedDate = schedule.PlannedDate,
                    CompletedDate = schedule.CompletedDate
                });
            }

            XmlSerializer scheduleSerializer = new(typeof(List<ScheduleDto>));
            try
            {
                using System.IO.FileStream stream = new("Schedule.xml", System.IO.FileMode.Create);
                scheduleSerializer.Serialize(stream, scheduleDtos);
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
                    Status = memo.Status,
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
            List<ScheduleDto> scheduleDtos = new();
            XmlSerializer scheduleSerializer = new(typeof(List<ScheduleDto>));
            try
            {
                using System.IO.FileStream stream = new("Schedule.xml", System.IO.FileMode.Open);
                scheduleDtos = (List<ScheduleDto>)scheduleSerializer.Deserialize(stream);
            }
            catch (Exception)
            {

            }
            await _scheduleService.ClearAsync();
            foreach (var schedule in scheduleDtos)
            {
                await _scheduleService.AddAsync(new()
                {
                    Title = schedule.Title,
                    Content = schedule.Content,
                    Status = schedule.Status,
                    EnableAlarm = schedule.EnableAlarm,
                    CreateDate = schedule.CreateDate,
                    UpdateDate = schedule.UpdateDate,
                    PlannedDate = schedule.PlannedDate,
                    CompletedDate = schedule.CompletedDate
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
                    Status = memo.Status,
                    CreateDate = memo.CreateDate,
                    UpdateDate = memo.UpdateDate,
                });
            }
        }
    }
}
