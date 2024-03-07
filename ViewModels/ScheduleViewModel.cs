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
    public class ScheduleViewModel : NavigationViewModel
    {
        private readonly IDialogHostService _dialogHostService;

        public ScheduleViewModel(IScheduleService service, IContainerProvider provider)
            : base(provider)
        {
            Schedules = new ObservableCollection<Schedule>();
            ExecuteCommand = new DelegateCommand<string>(Execute);
            SelectedCommand = new DelegateCommand<Schedule>(Selected);
            DeleteCommand = new DelegateCommand<Schedule>(Delete);
            _dialogHostService = provider.Resolve<IDialogHostService>();
            this._scheduleService = service;
        }

        private async void Delete(Schedule schedule)
        {
            try
            {
                var dialogResult = await _dialogHostService.ShowConfirmDialog("提示", $"确认删除待办事项:{schedule.Title} ?");
                if (dialogResult.Result != Prism.Services.Dialogs.ButtonResult.OK) return;

                //UpdateLoading(true);
                var deleteResult = await _scheduleService.DeleteAsync(schedule.Id);
                if (deleteResult is not null)
                {
                    var model = Schedules.FirstOrDefault(t => t.Id.Equals(schedule.Id));
                    if (model != null)
                        Schedules.Remove(model);
                    Aggregator.SendMessage($"待办事项{schedule.Title}已删除!");
                }
                deleteResult = await _scheduleService.DeleteAsync(schedule.Id);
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

        private Schedule _currentSchedule;

        /// <summary>
        /// 编辑选中/新增时对象
        /// </summary>
        public Schedule CurrentSchedule
        {
            get { return _currentSchedule; }
            set { _currentSchedule = value; RaisePropertyChanged(); }
        }

        /// <summary>
        /// 添加待办
        /// </summary>
        private void Add()
        {
            CurrentSchedule = new Schedule();
            IsRightDrawerOpen = true;
        }

        private async void Selected(Schedule obj)
        {
            try
            {
                //UpdateLoading(true);
                var scheduleResult = await _scheduleService.GetFirstOfDefaultAsync(obj.Id);
                if (scheduleResult is not null)
                {
                    CurrentSchedule = scheduleResult;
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
            if (string.IsNullOrWhiteSpace(CurrentSchedule.Title) ||
                string.IsNullOrWhiteSpace(CurrentSchedule.Content))
                return;

            //UpdateLoading(true);

            try
            {
                if (CurrentSchedule.Id > 0)
                {
                    var updateResult = await _scheduleService.UpdateAsync(CurrentSchedule);
                    if (updateResult is not null)
                    {
                        var schedule = Schedules.FirstOrDefault(t => t.Id == CurrentSchedule.Id);
                        if (schedule != null)
                        {
                            schedule.Title = CurrentSchedule.Title;
                            schedule.Content = CurrentSchedule.Content;
                            schedule.Status = CurrentSchedule.Status;
                            schedule.UpdateDate = DateTime.Now;
                        }
                    }
                    IsRightDrawerOpen = false;
                }
                else
                {
                    var addResult = await _scheduleService.AddAsync(CurrentSchedule);
                    if (addResult is not null)
                    {
                        Schedules.Add(addResult);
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

        private ObservableCollection<Schedule> _schedules;
        private readonly IScheduleService _scheduleService;

        public ObservableCollection<Schedule> Schedules
        {
            get { return _schedules; }
            set { _schedules = value; RaisePropertyChanged(); }
        }

        /// <summary>
        /// 获取数据
        /// </summary>
        async void GetDataAsync()
        {
            //UpdateLoading(true);

            int Status = SelectedIndex == 0 ? -1 : SelectedIndex == 2 ? 1 : 0;

            var scheduleResult = await _scheduleService.GetAllFilterAsync(new PagingParameter()
            {
                PageIndex = 0,
                PageSize = 100,
                Search = Search,
            }, Status);

            if (scheduleResult is not null)
            {
                Schedules.Clear();
                foreach (var item in scheduleResult)
                {
                    Schedules.Add(item);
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
