using MaterialDesignThemes.Wpf;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Typhoon.Workbench.Common;
using Typhoon.Workbench.Models;

namespace Typhoon.Workbench.ViewModels
{
    public class AddOrUpdateScheduleViewModel : BindableBase, IDialogHostAware
    {
        public string DialogHostName { get; set; }
        public string DialogTitle { get; set; }

        public DelegateCommand SaveCommand { get; set; }
        public DelegateCommand CancelCommand { get; set; }
        public AddOrUpdateScheduleViewModel()
        {
            SaveCommand = new DelegateCommand(Save);
            CancelCommand = new DelegateCommand(Cancel);
        }

        private Schedule _model;

        /// <summary>
        /// 新增或编辑的Schedule实体
        /// </summary>
        public Schedule Model
        {
            get { return _model; }
            set { _model = value; RaisePropertyChanged(); }
        }

        private string _date;
        public string Date
        {
            get { return _date; }
            set
            {
                string tmp = value + " " + Time;
                if (DateTime.TryParse(tmp, out DateTime result))
                {
                    SetProperty(ref _date, result.ToString("yyyy-MM-dd"));
                    Time = result.ToString("HH:mm");
                    Model.PlannedDate = result;
                }
                else
                {
                    result = (Model.PlannedDate>DateTime.MinValue)?Model.PlannedDate:DateTime.Now;
                    SetProperty(ref _date, result.ToString("yyyy-MM-dd"));
                    Time = result.ToString("HH:mm");
                    Model.PlannedDate = result;
                }
            }
        }

        private string _time;
        public string Time
        {
            get { return _time; }
            set
            {
                string tmp = Date + " " + value;
                if (DateTime.TryParse(tmp, out DateTime result))
                {
                    SetProperty(ref _time, result.ToString("HH:mm"));
                    Model.PlannedDate = result;
                }
                else
                {
                    result = (Model.PlannedDate > DateTime.MinValue) ? Model.PlannedDate : DateTime.Now;
                    SetProperty(ref _time, result.ToString("HH:mm"));
                    Model.PlannedDate = result;
                }
            }
        }

        private bool _canChangeStatus;
        /// <summary>
        /// 在编辑状态是否可以更改状态,默认为否。可通过Toggle Button更改状态。
        /// </summary>
        public bool CanChangeStatus 
        {
            get { return _canChangeStatus; }
            set { _canChangeStatus = value; RaisePropertyChanged(); }
        }

        //private bool _enableAlarm;
        ///// <summary>
        ///// 是否启动闹铃弹窗
        ///// </summary>
        //public bool EnableAlarm
        //{
        //    get { return _enableAlarm; }
        //    set { SetProperty(ref _enableAlarm, value); }
        //}

        /// <summary>
        /// 取消
        /// </summary>
        private void Cancel()
        {
            if (DialogHost.IsDialogOpen(DialogHostName))
                DialogHost.Close(DialogHostName, new DialogResult(ButtonResult.No)); //取消返回NO告诉操作结束
        }

        /// <summary>
        /// 确定
        /// </summary>
        private void Save()
        {
            if (string.IsNullOrWhiteSpace(Model.Title) ||
                string.IsNullOrWhiteSpace(Model.Content)) return;

            if (DialogHost.IsDialogOpen(DialogHostName))
            {
                //确定时,把编辑的实体返回并且返回OK
                DialogParameters param = new DialogParameters();
                param.Add("Value", Model);
                DialogHost.Close(DialogHostName, new DialogResult(ButtonResult.OK, param));
            }
        }

        public void OnDialogOpened(IDialogParameters parameters)
        {
            if (parameters.ContainsKey("Value"))
            {
                Model = parameters.GetValue<Schedule>("Value");
                if (Model.Id > 0)
                {
                    CanChangeStatus = false;
                    DialogTitle = "编辑待办事项";
                }
                else
                {
                    CanChangeStatus = true;
                    DialogTitle = "添加待办事项";
                }
            }
        }
    }
}
