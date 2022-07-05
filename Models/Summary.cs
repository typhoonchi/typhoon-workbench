using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Typhoon.Workbench.Models
{
    public class Summary : BindableBase
    {
        private int _sum;
        private int _completedCount;
        private int _memoeCount;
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
        public int MemoeCount
        {
            get { return _memoeCount; }
            set { SetProperty(ref _memoeCount, value); }
        }

        /// <summary>
        /// 完成比例
        /// </summary>
        public string CompletedRatio
        {
            get { return _completedRatio; }
            set { SetProperty(ref _completedRatio, value); }
        }

        private ObservableCollection<ToDo> todoList;
        private ObservableCollection<Memo> memoList;

        /// <summary>
        /// 待办事项列表
        /// </summary>
        public ObservableCollection<ToDo> ToDoList
        {
            get { return todoList; }
            set { SetProperty(ref todoList, value); }
        }

        /// <summary>
        /// 备忘录列表
        /// </summary>
        public ObservableCollection<Memo> MemoList
        {
            get { return memoList; }
            set { SetProperty(ref memoList, value); }
        }
    }
}
