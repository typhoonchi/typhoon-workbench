using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace Typhoon.Workbench.Models
{
    public class Summary : BindableBase
    {
        private int _sum;
        private int _completedCount;
        private int _memoCount;
        private string _completedRatio;


        /// <summary>
        /// 待办事项总数
        /// </summary>
        public int Sum
        {
            get { return _sum; }
            set { SetProperty(ref _sum, value); }
        }

        /// <summary>
        /// 完成待办事项数量
        /// </summary>
        public int CompletedCount
        {
            get { return _completedCount; }
            set { SetProperty(ref _completedCount, value); }
        }

        /// <summary>
        /// 备忘录数量
        /// </summary>
        public int MemoCount
        {
            get { return _memoCount; }
            set { SetProperty(ref _memoCount, value); }
        }

        /// <summary>
        /// 完成比例
        /// </summary>
        public string CompletedRatio
        {
            get { return _completedRatio; }
            set { SetProperty(ref _completedRatio, value); }
        }

        private ObservableCollection<Schedule> _scheduleList;
        private ObservableCollection<Memo> _memoList;
        //private ObservableCollection<DispatcherTimer> _alarmTimerList;

        /// <summary>
        /// 待办事项列表
        /// </summary>
        public ObservableCollection<Schedule> ScheduleList
        {
            get { return _scheduleList; }
            set { SetProperty(ref _scheduleList, value); }
        }

        /// <summary>
        /// 备忘录列表
        /// </summary>
        public ObservableCollection<Memo> MemoList
        {
            get { return _memoList; }
            set { SetProperty(ref _memoList, value); }
        }

        
    }
}
