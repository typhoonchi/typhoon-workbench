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
        private readonly IToDoService _toDoService;
        private readonly IMemoService _memoService;
        private readonly IDialogHostService _dialogHostService;
        private readonly IRegionManager _regionManager;
        public DelegateCommand<string> ExecuteCommand { get; private set; }
        //public DelegateCommand<ToDo> SelectedCommand { get; private set; }
        public DelegateCommand<Schedule> DeleteCommand { get; private set; }
        public DelegateCommand<Schedule> EditToDoCommand { get; private set; }
        public DelegateCommand<Schedule> ChangeToDoStatusCommand { get; private set; }
        public DelegateCommand<Memo> EditMemoCommand { get; private set; }
        public DelegateCommand<TaskBar> NavigateCommand { get; private set; }

        public IndexViewModel(IContainerProvider containerProvider, IDialogHostService dialogHostService) : base(containerProvider)
        {
            Title = $"{DateTime.Now.GetDateTimeFormats('D')[1].ToString()}";
            CreateTaskBars();
            _toDoService = containerProvider.Resolve<IToDoService>();
            _dialogHostService = containerProvider.Resolve<IDialogHostService>();
            _memoService = containerProvider.Resolve<IMemoService>();
            _regionManager = containerProvider.Resolve<IRegionManager>();

            ExecuteCommand = new DelegateCommand<string>(Execute);
            EditMemoCommand = new DelegateCommand<Memo>(AddOrUpdateMemo);
            EditToDoCommand = new DelegateCommand<Schedule>(AddOrUpdateToDo);
            ChangeToDoStatusCommand = new DelegateCommand<Schedule>(ChangeToDoStatus);
            DeleteCommand = new DelegateCommand<Schedule>(DeleteToDo);
            NavigateCommand = new DelegateCommand<TaskBar>(Navigate);
        }

        private void Navigate(TaskBar taskBar)
        {
            if (string.IsNullOrEmpty(taskBar.Target))
                return;
            if (taskBar.Target == "ToDoView")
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
                keyValuePairs.Add("Value", 2); // In ToDoView, Combox已完成的筛选序号为2
            }
            _regionManager.Regions[PrismManager.MainViewRegionName].RequestNavigate(taskBar.Target, keyValuePairs);
           
        }
        private void Execute(string obj)
        {
            switch (obj)
            {
                case "新增待办": AddOrUpdateToDo(null); break;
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

        private async void AddOrUpdateToDo(Schedule toDo)
        {
            DialogParameters dialogParam = new();
            if (toDo != null)
            {
                var model = new Schedule();
                model.Id = toDo.Id;
                model.Title = toDo.Title;
                model.Content = toDo.Content;
                model.UpdateDate = toDo.UpdateDate;
                model.CreateDate = toDo.CreateDate;
                model.CompletedDate = toDo.CompletedDate;
                model.PlannedDate = toDo.PlannedDate == DateTime.MinValue ? DateTime.Now : toDo.PlannedDate;
                model.EnableAlarm = toDo.EnableAlarm;
                dialogParam.Add("Value", model);
            }
            else
            {
                var model = new Schedule();
                model.PlannedDate = DateTime.Now;
                dialogParam.Add("Value", model);
            }

            var dialogResult = await _dialogHostService.ShowDialog("AddOrUpdateToDoView", dialogParam);
            if (dialogResult.Result == ButtonResult.OK)
            {
                try
                {
                    //UpdateLoading(true);
                    var toDoFromDialog = dialogResult.Parameters.GetValue<Schedule>("Value");
                    // Update
                    if (toDoFromDialog.Id > 0)
                    {
                        var updateResult = await _toDoService.UpdateAsync(toDoFromDialog);
                        if (updateResult is not null)
                        {
                            var todoModel = _summary.ToDoList.FirstOrDefault(t => t.Id.Equals(toDoFromDialog.Id));
                            if (todoModel != null)
                            {
                                todoModel.Title = updateResult.Title;
                                todoModel.Content = updateResult.Content;
                                todoModel.UpdateDate = updateResult.UpdateDate;
                                todoModel.EnableAlarm = updateResult.EnableAlarm;
                                todoModel.PlannedDate = updateResult.PlannedDate;
                                UpdateAlarmTimer(todoModel);
                                Aggregator.SendMessage($"待办事项『{todoModel.Title}』已更新");
                            }
                        }
                    }
                    // Add
                    else
                    {
                        var addResult = await _toDoService.AddAsync(toDoFromDialog);
                        if (addResult is not null)
                        {
                            _summary.ToDoList.Add(addResult);
                            _summary.Sum = _summary.ToDoList.Count;
                            _summary.CompletedCount = _summary.ToDoList.Where(t => t.Status == 1).ToList().Count;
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

        private async void ChangeToDoStatus(Schedule toDo)
        {
            try
            {
                //UpdateLoading(true);
               
                if (toDo.Status == 1)
                {
                    toDo.EnableAlarm = false;
                   
                    toDo.CompletedDate = DateTime.Now;
                }
                var updateResult = await _toDoService.UpdateAsync(toDo);
                if (updateResult is not null)
                {
                    var todo = _summary.ToDoList.FirstOrDefault(t => t.Id.Equals(toDo.Id));
                    if (todo != null)
                    {
                        //_summary.ToDoList.Remove(todo);
                        _summary.CompletedCount = _summary.ToDoList.Where(t => t.Status == 1).ToList().Count; ;
                        _summary.CompletedRatio = (_summary.CompletedCount / (double)_summary.Sum).ToString("0%");
                        this.TaskBarsContentRefresh();
                        UpdateAlarmTimer(toDo);
                        if (todo.Status == 1)
                            Aggregator.SendMessage($"待办事项『{todo.Title}』已完成");
                        else
                            Aggregator.SendMessage($"待办事项『{todo.Title}』未完成");
                    }

                }
            }
            finally
            {
                //UpdateLoading(false);
            }
        }

        private async void DeleteToDo(Schedule toDo)
        {
            try
            {
                var dialogResult = await _dialogHostService.ShowConfirmDialog("提示", $"确认删除待办事项:{toDo.Title} ?");
                if (dialogResult.Result != Prism.Services.Dialogs.ButtonResult.OK) return;

                //UpdateLoading(true);
                var deleteResult = await _toDoService.DeleteAsync(toDo.Id);
                if (deleteResult is not null)
                {
                    _summary.ToDoList.Remove(deleteResult);
                    _summary.Sum = _summary.ToDoList.Count;
                    _summary.CompletedCount = _summary.ToDoList.Where(t => t.Status == 1).ToList().Count; ;
                    _summary.CompletedRatio = (_summary.CompletedCount / (double)_summary.Sum).ToString("0%");
                    this.TaskBarsContentRefresh();
                    Aggregator.SendMessage($"待办事项『{toDo.Title}』已删除");
                }
            }
            finally
            {
                //UpdateLoading(false);
            }
        }
        public override async void OnNavigatedTo(NavigationContext navigationContext)
        {
            var summaryResult = await _toDoService.SummaryAsync();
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
            TaskBars.Add(new TaskBar() { Icon = "FormatListChecks", Title = "汇总", Color = "#FF0CA0FF", Target = "ToDoView" });
            TaskBars.Add(new TaskBar() { Icon = "CheckboxMarkedCirclePlusOutline", Title = "已完成", Color = "#FF1ECA3A", Target = "ToDoView" });
            TaskBars.Add(new TaskBar() { Icon = "CheckAll", Title = "完成率", Color = "#FF02C6DC", Target = "" });
            TaskBars.Add(new TaskBar() { Icon = "NoteTextOutline", Title = "备忘录", Color = "#FFFFA000", Target = "MemoView" });
        }

        private void TaskBarsContentRefresh()
        {
            TaskBars[0].Content = _summary.Sum.ToString();
            TaskBars[1].Content = _summary.CompletedCount.ToString();
            TaskBars[2].Content = _summary.CompletedRatio;
            TaskBars[3].Content = _summary.MemoCount.ToString();
        }

        private void UpdateAlarmTimer(Schedule toDo)
        {
            if (!toDo.EnableAlarm)
            {
                if (toDo.AlarmTimer is null)
                    return;
                else if (toDo.AlarmTimer.IsEnabled)
                    toDo.AlarmTimer.Stop();
            }
            else
            {
                if (toDo.PlannedDate <= DateTime.Now)
                    return;
                //超过24小时，不设提醒
                if (toDo.PlannedDate > DateTime.Now.AddDays(1))
                    return;
                if (toDo.AlarmTimer is null)
                {
                    toDo.AlarmTimer = new();
                    toDo.AlarmTimer.Tick += (s, e) => ShowAlarmMessage(s, e, toDo);
                }

                toDo.AlarmTimer.Interval = toDo.PlannedDate.Subtract(DateTime.Now);
                toDo.AlarmTimer.Start();
            }
        }

        private void UpdateAlarmTimerList()
        {
            foreach(var toDo in _summary.ToDoList)
            {
                UpdateAlarmTimer(toDo);
            }
        }

        private void ShowAlarmMessage(object sender, EventArgs e, Schedule toDo)
        {
            App.Current.MainWindow.Activate();
            if (App.Current.MainWindow.WindowState == WindowState.Minimized)
            {
                App.Current.MainWindow.WindowState = WindowState.Normal;
                App.Current.MainWindow.ShowInTaskbar = true;
                App.Current.MainWindow.Activate();
            }
            Aggregator.SendMessage($"待办事项『{toDo.Title}』到点提醒",model:toDo,filterName:"Alarm");
            if (toDo.AlarmTimer.IsEnabled)
                toDo.AlarmTimer.Stop();
        }
    }
}
