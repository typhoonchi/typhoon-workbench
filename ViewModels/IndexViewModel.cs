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

namespace Typhoon.Workbench.ViewModels
{
    public class IndexViewModel : NavigationViewModel
    {
        private readonly IToDoService _toDoService;
        private readonly IMemoService _memoService;
        private readonly IDialogHostService _dialogHostService;
        private readonly IRegionManager _regionManager;

        public DelegateCommand<string> ExecuteCommand { get; private set; }
        public DelegateCommand<ToDo> SelectedCommand { get; private set; }
        public DelegateCommand<ToDo> DeleteCommand { get; private set; }

        private ObservableCollection<ToDo> _toDos;
        private string _title;
        /// <summary>
        /// 标题
        /// </summary>
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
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

        public IndexViewModel(IToDoService toDoservice, IContainerProvider containerProvider) : base(containerProvider)
        {
            Title = $"愉快的一天 {DateTime.Now.GetDateTimeFormats('D')[1].ToString()}";
            CreateTaskBars();
            _toDoService = toDoservice;
            _dialogHostService = containerProvider.Resolve<IDialogHostService>();
        }

        private void CreateTaskBars()
        {
            TaskBars = new ObservableCollection<TaskBar>();
            TaskBars.Add(new TaskBar() { Icon = "ClockFast", Title = "汇总", Color = "#FF0CA0FF", Target = "ToDoView" });
            TaskBars.Add(new TaskBar() { Icon = "ClockCheckOutline", Title = "已完成", Color = "#FF1ECA3A", Target = "ToDoView" });
            TaskBars.Add(new TaskBar() { Icon = "ChartLineVariant", Title = "完成比例", Color = "#FF02C6DC", Target = "" });
            TaskBars.Add(new TaskBar() { Icon = "PlaylistStar", Title = "备忘录", Color = "#FFFFA000", Target = "MemoView" });
        }
    }
}
