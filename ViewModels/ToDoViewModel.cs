using Prism.Commands;
using Prism.Ioc;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Typhoon.Workbench.Common;
using Typhoon.Workbench.Common.Extensions;
using Typhoon.Workbench.Models;
using Typhoon.Workbench.Services;

namespace Typhoon.Workbench.ViewModels
{
    public class ToDoViewModel : NavigationViewModel
    {
        private readonly IDialogHostService _dialogHostService;

        public ToDoViewModel(IToDoService service, IContainerProvider provider)
            : base(provider)
        {
            ToDos = new ObservableCollection<Schedule>();
            ExecuteCommand = new DelegateCommand<string>(Execute);
            SelectedCommand = new DelegateCommand<Schedule>(Selected);
            DeleteCommand = new DelegateCommand<Schedule>(Delete);
            _dialogHostService = provider.Resolve<IDialogHostService>();
            this._toDoService = service;
        }

        private async void Delete(Schedule toDo)
        {
            try
            {
                var dialogResult = await _dialogHostService.ShowConfirmDialog("提示", $"确认删除待办事项:{toDo.Title} ?");
                if (dialogResult.Result != Prism.Services.Dialogs.ButtonResult.OK) return;

                //UpdateLoading(true);
                var deleteResult = await _toDoService.DeleteAsync(toDo.Id);
                if (deleteResult is not null)
                {
                    var model = ToDos.FirstOrDefault(t => t.Id.Equals(toDo.Id));
                    if (model != null)
                        ToDos.Remove(model);
                    Aggregator.SendMessage($"待办事项{toDo.Title}已删除!");
                }
                deleteResult = await _toDoService.DeleteAsync(toDo.Id);
            }
            finally
            {
                //UpdateLoading(false);
            }
        }

        private void Execute(string obj)
        {
            switch (obj)
            {
                case "新增": Add(); break;
                case "查询": GetDataAsync(); break;
                case "保存": Save(); break;
            }
        }

        private int _selectedIndex;

        /// <summary>
        /// 下拉列表选中状态值
        /// </summary>
        public int SelectedIndex
        {
            get { return _selectedIndex; }
            set { _selectedIndex = value; RaisePropertyChanged(); }
        }


        private string _search;

        /// <summary>
        /// 搜索条件
        /// </summary>
        public string Search
        {
            get { return _search; }
            set { _search = value; RaisePropertyChanged(); }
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

        private Schedule _currentToDo;

        /// <summary>
        /// 编辑选中/新增时对象
        /// </summary>
        public Schedule CurrentToDo
        {
            get { return _currentToDo; }
            set { _currentToDo = value; RaisePropertyChanged(); }
        }

        /// <summary>
        /// 添加待办
        /// </summary>
        private void Add()
        {
            CurrentToDo = new Schedule();
            IsRightDrawerOpen = true;
        }

        private async void Selected(Schedule obj)
        {
            try
            {
                //UpdateLoading(true);
                var todoResult = await _toDoService.GetFirstOfDefaultAsync(obj.Id);
                if (todoResult is not null)
                {
                    CurrentToDo = todoResult;
                    IsRightDrawerOpen = true;
                }
            }
            catch (Exception /*ex*/)
            {
            }
            finally
            {
                //UpdateLoading(false);
            }
        }

        private async void Save()
        {
            if (string.IsNullOrWhiteSpace(CurrentToDo.Title) ||
                string.IsNullOrWhiteSpace(CurrentToDo.Content))
                return;

            //UpdateLoading(true);

            try
            {
                if (CurrentToDo.Id > 0)
                {
                    var updateResult = await _toDoService.UpdateAsync(CurrentToDo);
                    if (updateResult is not null)
                    {
                        var todo = ToDos.FirstOrDefault(t => t.Id == CurrentToDo.Id);
                        if (todo != null)
                        {
                            todo.Title = CurrentToDo.Title;
                            todo.Content = CurrentToDo.Content;
                            todo.Status = CurrentToDo.Status;
                            todo.UpdateDate = DateTime.Now;
                        }
                    }
                    IsRightDrawerOpen = false;
                }
                else
                {
                    var addResult = await _toDoService.AddAsync(CurrentToDo);
                    if (addResult is not null)
                    {
                        ToDos.Add(addResult);
                        IsRightDrawerOpen = false;
                    }
                }
            }
            catch (Exception /*ex*/)
            {

            }
            finally
            {
                //UpdateLoading(false);
            }
        }

        public DelegateCommand<string> ExecuteCommand { get; private set; }
        public DelegateCommand<Schedule> SelectedCommand { get; private set; }
        public DelegateCommand<Schedule> DeleteCommand { get; private set; }

        private ObservableCollection<Schedule> toDos;
        private readonly IToDoService _toDoService;

        public ObservableCollection<Schedule> ToDos
        {
            get { return toDos; }
            set { toDos = value; RaisePropertyChanged(); }
        }

        /// <summary>
        /// 获取数据
        /// </summary>
        async void GetDataAsync()
        {
            //UpdateLoading(true);

            int Status = SelectedIndex == 0 ? -1 : SelectedIndex == 2 ? 1 : 0;

            var todoResult = await _toDoService.GetAllFilterAsync(new PagingParameter()
            {
                PageIndex = 0,
                PageSize = 100,
                Search = Search,
            }, Status);

            if (todoResult is not null)
            {
                ToDos.Clear();
                foreach (var item in todoResult)
                {
                    ToDos.Add(item);
                }
            }
            //UpdateLoading(false);
        }

        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            base.OnNavigatedTo(navigationContext);
            if (navigationContext.Parameters.ContainsKey("Value"))
                SelectedIndex = navigationContext.Parameters.GetValue<int>("Value");
            else
                SelectedIndex = 0;
            GetDataAsync();
        }
    }
}
