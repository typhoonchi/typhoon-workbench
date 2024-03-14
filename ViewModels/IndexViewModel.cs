using Prism.Commands;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Typhoon.Workbench.Common;
using Typhoon.Workbench.Services;
using Typhoon.Workbench.Models;
using System.Collections.ObjectModel;
using Prism.Services.Dialogs;
using Typhoon.Workbench.Common.Extensions;
using Typhoon.Workbench.Views;

namespace Typhoon.Workbench.ViewModels
{
    public class IndexViewModel : NavigationViewModel
    {
        private readonly IScheduleService _scheduleService;
        private readonly IMemoService _memoService;
        private readonly IDialogHostService _dialogHostService;
        private readonly IRegionManager _regionManager;
        public DelegateCommand<string> ExecuteCommand { get; private set; }
        //public DelegateCommand<Schedule> SelectedCommand { get; private set; }
        public DelegateCommand<Schedule> DeleteScheduleCommand { get; private set; }
        public DelegateCommand<Schedule> EditScheduleCommand { get; private set; }
        public DelegateCommand<Schedule> ChangeScheduleStatusCommand { get; private set; }
        public DelegateCommand<Memo> DeleteMemoCommand { get; private set; }
        public DelegateCommand<Memo> EditMemoCommand { get; private set; }
        public DelegateCommand<Memo> ChangeMemoStatusCommand { get; private set; }
        public DelegateCommand<TaskBar> NavigateCommand { get; private set; }

        public IndexViewModel(IContainerProvider containerProvider, IDialogHostService dialogHostService) : base(containerProvider)
        {
            Title = $"{DateTime.Now.GetDateTimeFormats('D')[1]} {DateTime.Now:hh:mm:ss}";
            CreateTaskBars();
            _scheduleService = containerProvider.Resolve<IScheduleService>();
            _dialogHostService = containerProvider.Resolve<IDialogHostService>();
            _memoService = containerProvider.Resolve<IMemoService>();
            _regionManager = containerProvider.Resolve<IRegionManager>();

            ExecuteCommand = new DelegateCommand<string>(Execute);
            EditScheduleCommand = new DelegateCommand<Schedule>(AddOrUpdateSchedule);
            ChangeScheduleStatusCommand = new DelegateCommand<Schedule>(ChangeScheduleStatus);
            DeleteScheduleCommand = new DelegateCommand<Schedule>(DeleteSchedule);
            EditMemoCommand = new DelegateCommand<Memo>(AddOrUpdateMemo);
            ChangeMemoStatusCommand = new DelegateCommand<Memo>(ChangeMemoStatus);
            DeleteMemoCommand = new DelegateCommand<Memo>(DeleteMemo);
            NavigateCommand = new DelegateCommand<TaskBar>(Navigate);

            System.Windows.Threading.DispatcherTimer timer = new()
            {
                Interval = new TimeSpan(0, 0, 0, 0, 100)
            };
            timer.Tick += (s, e) =>
            {
                Title = $"{DateTime.Now.GetDateTimeFormats('D')[1]} {DateTime.Now:hh:mm:ss}";
            };
            timer.IsEnabled = true;

        }

        private void Navigate(TaskBar taskBar)
        {
            if (string.IsNullOrEmpty(taskBar.Target))
                return;
            if (taskBar.Target == "ScheduleView")
            {
                var mainWindow = (MainView)App.Current.MainWindow;
                var mainViewModel = mainWindow.DataContext as MainViewModel;
                mainViewModel.SelectedIndex = 1;
            }
            else if (taskBar.Target == "MemoView")
            {
                var mainWindow = (MainView)App.Current.MainWindow;
                var mainViewModel = mainWindow.DataContext as MainViewModel;
                mainViewModel.SelectedIndex = 2;
            }
            NavigationParameters keyValuePairs = new NavigationParameters();
            if (taskBar.Title == "已完成")
            {
                keyValuePairs.Add("Value", 2); // In ScheduleView, Combox已完成的筛选序号为2
            }
            _regionManager.Regions[PrismManager.MainViewRegionName].RequestNavigate(taskBar.Target, keyValuePairs);
           
        }
        private void Execute(string obj)
        {
            switch (obj)
            {
                case "新增待办": AddOrUpdateSchedule(null); break;
                case "新增备忘录": AddOrUpdateMemo(null); break;
            }
        }

        private async void AddOrUpdateMemo(Memo memo)
        {
            DialogParameters dialogParam = new();
            if (memo != null)
            {
                var model = new Memo();
                model.Id = memo.Id;
                model.Title = memo.Title;
                model.Content = memo.Content;
                model.Status = memo.Status;
                model.UpdateDate = memo.UpdateDate;
                model.CreateDate = memo.CreateDate;
                dialogParam.Add("Value", model);
            }

            var dialogResult = await _dialogHostService.ShowDialog("AddOrUpdateMemoView", dialogParam);
            if (dialogResult.Result == ButtonResult.OK)
            {
                try
                {
                    //UpdateLoading(true);
                    var memoFromDialog = dialogResult.Parameters.GetValue<Memo>("Value");
                    if (memoFromDialog.Id > 0)
                    {
                        var updateResult = await _memoService.UpdateAsync(memoFromDialog);
                        if (updateResult is not null)
                        {
                            var memoModel = _summary.MemoList.FirstOrDefault(t => t.Id.Equals(memoFromDialog.Id));
                            if (memoModel != null)
                            {
                                memoModel.Title = updateResult.Title;
                                memoModel.Content = updateResult.Content;
                            }
                        }
                    }
                    else
                    {
                        var addResult = await _memoService.AddAsync(memoFromDialog);
                        if (addResult is not null)
                        {
                            _summary.MemoList.Add(addResult);
                            _summary.MemoCount = _summary.MemoList.Count;
                            this.TaskBarsContentRefresh();
                        }
                    }
                }
                finally
                {
                    //UpdateLoading(false);
                    TaskBarsContentRefresh();
                }
            }
        }

        private async void AddOrUpdateSchedule(Schedule schedule)
        {
            DialogParameters dialogParam = new();
            if (schedule != null)
            {
                var model = new Schedule();
                model.Id = schedule.Id;
                model.Title = schedule.Title;
                model.Content = schedule.Content;
                model.UpdateDate = schedule.UpdateDate;
                model.CreateDate = schedule.CreateDate;
                model.CompletedDate = schedule.CompletedDate;
                model.PlannedDate = schedule.PlannedDate == DateTime.MinValue ? DateTime.Now : schedule.PlannedDate;
                model.EnableAlarm = schedule.EnableAlarm;
                dialogParam.Add("Value", model);
            }
            else
            {
                var model = new Schedule();
                model.PlannedDate = DateTime.Now;
                dialogParam.Add("Value", model);
            }

            var dialogResult = await _dialogHostService.ShowDialog("AddOrUpdateScheduleView", dialogParam);
            if (dialogResult.Result == ButtonResult.OK)
            {
                try
                {
                    //UpdateLoading(true);
                    var scheduelFromDialog = dialogResult.Parameters.GetValue<Schedule>("Value");
                    // Update
                    if (scheduelFromDialog.Id > 0)
                    {
                        var updateResult = await _scheduleService.UpdateAsync(scheduelFromDialog);
                        if (updateResult is not null)
                        {
                            var scheduleModel = _summary.ScheduleList.FirstOrDefault(t => t.Id.Equals(scheduelFromDialog.Id));
                            if (scheduleModel != null)
                            {
                                scheduleModel.Title = updateResult.Title;
                                scheduleModel.Content = updateResult.Content;
                                scheduleModel.UpdateDate = updateResult.UpdateDate;
                                scheduleModel.EnableAlarm = updateResult.EnableAlarm;
                                scheduleModel.PlannedDate = updateResult.PlannedDate;
                                UpdateAlarmTimer(scheduleModel);
                                Aggregator.SendMessage($"待办事项『{scheduleModel.Title}』已更新");
                            }
                        }
                    }
                    // Add
                    else
                    {
                        var addResult = await _scheduleService.AddAsync(scheduelFromDialog);
                        if (addResult is not null)
                        {
                            _summary.ScheduleList.Add(addResult);
                            _summary.Sum = _summary.ScheduleList.Count;
                            _summary.CompletedCount = _summary.ScheduleList.Where(t => t.Status == 1).ToList().Count;
                            _summary.CompletedRatio = (_summary.CompletedCount / (double)_summary.Sum).ToString("0%");
                            this.TaskBarsContentRefresh();
                            Aggregator.SendMessage($"新增待办事项『{addResult.Title}』");
                        }
                    }
                }
                finally
                {
                    //UpdateLoading(false);
                    TaskBarsContentRefresh();
                }
            }
        }

        private async void ChangeScheduleStatus(Schedule schedule)
        {
            try
            {
                //UpdateLoading(true);
               
                if (schedule.Status == 1)
                {
                    schedule.EnableAlarm = false;
                    schedule.CompletedDate = DateTime.Now;
                }
                var updateResult = await _scheduleService.UpdateAsync(schedule);
                if (updateResult is not null)
                {
                    var result = _summary.ScheduleList.FirstOrDefault(t => t.Id.Equals(schedule.Id));
                    if (result != null)
                    {
                        //_summary.ScheduleList.Remove(Schedule);
                        _summary.CompletedCount = _summary.ScheduleList.Where(t => t.Status == 1).ToList().Count; ;
                        _summary.CompletedRatio = (_summary.CompletedCount / (double)_summary.Sum).ToString("0%");
                        this.TaskBarsContentRefresh();
                        UpdateAlarmTimer(schedule);
                        if (schedule.Status == 1)
                            Aggregator.SendMessage($"待办事项『{schedule.Title}』已完成");
                        else
                            Aggregator.SendMessage($"待办事项『{schedule.Title}』未完成");
                    }

                }
            }
            finally
            {
                //UpdateLoading(false);
            }
        }

        private async void ChangeMemoStatus(Memo memo)
        {
            try
            {
                //UpdateLoading(true);

                var updateResult = await _memoService.UpdateAsync(memo);
                if (updateResult is not null)
                {
                    var result = _summary.MemoList.FirstOrDefault(t => t.Id.Equals(memo.Id));
                    if (result != null)
                    {
                        
                        this.TaskBarsContentRefresh();
                       
                        if (memo.Status == 1)
                            Aggregator.SendMessage($"备忘录『{memo.Title}』已隐藏");
                        
                    }

                }
            }
            finally
            {
                //UpdateLoading(false);
            }
        }

        private async void DeleteSchedule(Schedule schedule)
        {
            try
            {
                var dialogResult = await _dialogHostService.ShowConfirmDialog("提示", $"确认删除待办事项:{schedule.Title} ?");
                if (dialogResult.Result != Prism.Services.Dialogs.ButtonResult.OK) return;

                //UpdateLoading(true);
                var deleteResult = await _scheduleService.DeleteAsync(schedule.Id);
                if (deleteResult is not null)
                {
                    _summary.ScheduleList.Remove(deleteResult);
                    _summary.Sum = _summary.ScheduleList.Count;
                    _summary.CompletedCount = _summary.ScheduleList.Where(t => t.Status == 1).ToList().Count; ;
                    _summary.CompletedRatio = (_summary.CompletedCount / (double)_summary.Sum).ToString("0%");
                    this.TaskBarsContentRefresh();
                    Aggregator.SendMessage($"待办事项『{schedule.Title}』已删除");
                }
            }
            finally
            {
                //UpdateLoading(false);
            }
        }

        private async void DeleteMemo(Memo memo)
        {
            try
            {
                var dialogResult = await _dialogHostService.ShowConfirmDialog("提示", $"确认删除备忘录:{memo.Title} ?");
                if (dialogResult.Result != Prism.Services.Dialogs.ButtonResult.OK) return;

                //UpdateLoading(true);
                var deleteResult = await _memoService.DeleteAsync(memo.Id);
                if (deleteResult is not null)
                {
                    _summary.MemoList.Remove(deleteResult);
                    _summary.MemoCount = _summary.MemoList.Count;
                    this.TaskBarsContentRefresh();
                    Aggregator.SendMessage($"备忘录『{memo.Title}』已删除");
                }
            }
            finally
            {
                //UpdateLoading(false);
            }
        }

        public override async void OnNavigatedTo(NavigationContext navigationContext)
        {
            var summaryResult = await _scheduleService.SummaryAsync();
            if (summaryResult is not null)
            {
                Summary = summaryResult;
                TaskBarsContentRefresh();
                UpdateAlarmTimerList();
            }
            base.OnNavigatedTo(navigationContext);
        }

        private string _title;
        /// <summary>
        /// 标题
        /// </summary>
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        private Summary _summary;
        public Summary Summary
        {
            get { return _summary; }
            set { SetProperty(ref _summary, value); }
        }

        private int _selectedIndex;
        /// <summary>
        /// 列表选中状态值
        /// </summary>
        public int SelectedIndex
        {
            get { return _selectedIndex; }
            set { SetProperty(ref _selectedIndex, value); }
        }

        private bool _isRightDrawerOpen;
        /// <summary>
        /// 右侧编辑窗口是否展开
        /// </summary>
        public bool IsRightDrawerOpen
        {
            get { return _isRightDrawerOpen; }
            set { _isRightDrawerOpen = value; RaisePropertyChanged(); }
        }

        private ObservableCollection<TaskBar> _taskBars;
        public ObservableCollection<TaskBar> TaskBars
        {
            get { return _taskBars; }
            set { SetProperty(ref _taskBars, value); }
        }

        private void CreateTaskBars()
        {
            TaskBars = new ObservableCollection<TaskBar>();
            TaskBars.Add(new TaskBar() { Icon = "FormatListChecks", Title = "汇总", Color = "#FF0CA0FF", Target = "ScheduleView" });
            TaskBars.Add(new TaskBar() { Icon = "CheckboxMarkedCirclePlusOutline", Title = "已完成", Color = "#FF1ECA3A", Target = "ScheduleView" });
            TaskBars.Add(new TaskBar() { Icon = "CheckAll", Title = "完成率", Color = "#FF02C6DC", Target = "" });
            TaskBars.Add(new TaskBar() { Icon = "NoteTextOutline", Title = "备忘录", Color = "#FFFFA000", Target = "MemoView" });
        }

        private void TaskBarsContentRefresh()
        {
            Title = $"{DateTime.Now.GetDateTimeFormats('D')[1].ToString()}";
            TaskBars[0].Content = _summary.Sum.ToString();
            TaskBars[1].Content = _summary.CompletedCount.ToString();
            TaskBars[2].Content = _summary.CompletedRatio;
            TaskBars[3].Content = _summary.MemoCount.ToString();
        }

        private void UpdateAlarmTimer(Schedule schedule)
        {
            if (!schedule.EnableAlarm)
            {
                if (schedule.AlarmTimer is null)
                    return;
                else if (schedule.AlarmTimer.IsEnabled)
                    schedule.AlarmTimer.Stop();
            }
            else
            {
                if (schedule.PlannedDate <= DateTime.Now)
                    return;
                //超过24*7小时，不设提醒
                if (schedule.PlannedDate > DateTime.Now.AddDays(7))
                    return;
                if (schedule.AlarmTimer is null)
                {
                    schedule.AlarmTimer = new();
                    schedule.AlarmTimer.Tick += (s, e) => ShowAlarmMessage(s, e, schedule);
                }

                schedule.AlarmTimer.Interval = schedule.PlannedDate.Subtract(DateTime.Now);
                schedule.AlarmTimer.Start();
            }
        }

        private void UpdateAlarmTimerList()
        {
            foreach(var schedule in _summary.ScheduleList)
            {
                UpdateAlarmTimer(schedule);
            }
        }

        private void ShowAlarmMessage(object sender, EventArgs e, Schedule schedule)
        {
            App.Current.MainWindow.Activate();
            if (App.Current.MainWindow.WindowState == WindowState.Minimized)
            {
                App.Current.MainWindow.WindowState = WindowState.Normal;
                App.Current.MainWindow.ShowInTaskbar = true;
                App.Current.MainWindow.Activate();
            }
            Aggregator.SendMessage($"待办事项『{schedule.Title}』到点提醒",model:schedule,filterName:"Alarm");
            if (schedule.AlarmTimer.IsEnabled)
                schedule.AlarmTimer.Stop();
        }
    }
}
