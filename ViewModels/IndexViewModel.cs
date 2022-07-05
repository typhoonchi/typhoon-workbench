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

namespace Typhoon.Workbench.ViewModels
{
    public class IndexViewModel : NavigationViewModel
    {
        private readonly IToDoService _toDoService;
        private readonly IMemoService _memoService;
        private readonly IDialogHostService _dialogHostService;
        private readonly IRegionManager _regionManager;

        public IndexViewModel(IContainerProvider containerProvider, IDialogHostService dialogHostService) : base(containerProvider)
        {
            Title = $"愉快的一天 {DateTime.Now.GetDateTimeFormats('D')[1].ToString()}";
            CreateTaskBars();
            _toDoService = containerProvider.Resolve<IToDoService>();
            _dialogHostService = containerProvider.Resolve<IDialogHostService>();
            _memoService = containerProvider.Resolve<MemoService>();
            _regionManager = containerProvider.Resolve<RegionManager>();

            ExecuteCommand = new DelegateCommand<string>(Execute);
        }

        private void Execute(string obj)
        {
            switch (obj)
            {
                case "新增待办": AddToDoAsync(null); break;
                case "新增备忘录": AddMemoAsync(null); break;
            }
        }

        private async void AddMemoAsync(ToDo toDo)
        {
            AddToDoAsync(toDo);
        }

        private async void AddToDoAsync(ToDo toDo)
        {
            DialogParameters dlgParam = new();
            if (toDo != null)
                dlgParam.Add("Value", toDo);

            var dialogResult = await _dialogHostService.ShowDialog("AddToDoView", dlgParam);
            if (dialogResult.Result == ButtonResult.OK)
            {
                try
                {
                    UpdateLoading(true);
                    var todo = dialogResult.Parameters.GetValue<ToDo>("Value");
                    if (todo.Id > 0)
                    {
                        var updateResult = await _toDoService.UpdateAsync(todo);
                        if (updateResult is not null)
                        {
                            var todoModel = _summary.ToDoList.FirstOrDefault(t => t.Id.Equals(todo.Id));
                            if (todoModel != null)
                            {
                                todoModel.Title = todo.Title;
                                todoModel.Content = todo.Content;
                            }
                        }
                    }
                    else
                    {
                        var addResult = await _toDoService.AddAsync(todo);
                        if (addResult is not null)
                        {
                            _summary.Sum += 1;
                            _summary.ToDoList.Add(addResult);
                            _summary.CompletedRatio = (_summary.CompletedCount / (double)_summary.Sum).ToString("0%");
                            this.Refresh();
                        }
                    }
                }
                finally
                {
                    UpdateLoading(false);
                }
            }
        }

        public DelegateCommand<string> ExecuteCommand { get; private set; }
        public DelegateCommand<ToDo> SelectedCommand { get; private set; }
        public DelegateCommand<ToDo> DeleteCommand { get; private set; }

        private ObservableCollection<ToDo> _toDoDtos;
        public ObservableCollection<ToDo> ToDoDtos
        {
            get { return _toDoDtos; }
            set { SetProperty(ref _toDoDtos, value); }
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

        async void AddOrUpdateToDo(ToDo model)
        {
            DialogParameters param = new DialogParameters();
            if (model is not null)
                param.Add("Value", model);

            var dialogResult = await _dialogHostService.ShowDialog("AddToDoView", param);
            if (dialogResult.Result == ButtonResult.OK)
            {
                try
                {
                    UpdateLoading(true);
                    var todo = dialogResult.Parameters.GetValue<ToDo>("Value");
                    if (todo.Id > 0)
                    {
                        var updateResult = await _toDoService.UpdateAsync(todo);
                        if (updateResult is not null)
                        {
                            var todoModel = _summary.ToDoList.FirstOrDefault(t => t.Id.Equals(todo.Id));
                            if (todoModel != null)
                            {
                                todoModel.Title = todo.Title;
                                todoModel.Content = todo.Content;
                            }
                        }
                    }
                    else
                    {
                        var addResult = await _toDoService.AddAsync(todo);
                        if (addResult is not null)
                        {
                            _summary.Sum += 1;
                            _summary.ToDoList.Add(addResult);
                            _summary.CompletedRatio = (_summary.CompletedCount / (double)_summary.Sum).ToString("0%");
                            this.Refresh();
                        }
                    }
                }
                finally
                {
                    UpdateLoading(false);
                }
            }
        }

        private void CreateTaskBars()
        {
            TaskBars = new ObservableCollection<TaskBar>();
            TaskBars.Add(new TaskBar() { Icon = "ClockFast", Title = "汇总", Color = "#FF0CA0FF", Target = "ToDoView" });
            TaskBars.Add(new TaskBar() { Icon = "ClockCheckOutline", Title = "已完成", Color = "#FF1ECA3A", Target = "ToDoView" });
            TaskBars.Add(new TaskBar() { Icon = "ChartLineVariant", Title = "完成比例", Color = "#FF02C6DC", Target = "" });
            TaskBars.Add(new TaskBar() { Icon = "PlaylistStar", Title = "备忘录", Color = "#FFFFA000", Target = "MemoView" });
        }

        private void Refresh()
        {
            TaskBars[0].Content = _summary.Sum.ToString();
            TaskBars[1].Content = _summary.CompletedCount.ToString();
            TaskBars[2].Content = _summary.CompletedRatio;
            TaskBars[3].Content = _summary.MemoeCount.ToString();
        }
    }
}
