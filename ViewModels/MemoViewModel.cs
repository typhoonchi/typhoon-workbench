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
    public class MemoViewModel : NavigationViewModel
    {
        private readonly IDialogHostService _dialogHostService;

        public MemoViewModel(IMemoService service, IContainerProvider provider)
            : base(provider)
        {
            Memos = new ObservableCollection<Memo>();
            ExecuteCommand = new DelegateCommand<string>(Execute);
            SelectedCommand = new DelegateCommand<Memo>(Selected);
            DeleteCommand = new DelegateCommand<Memo>(Delete);
            _dialogHostService = provider.Resolve<IDialogHostService>();
            this._memoService = service;
        }

        private async void Delete(Memo memo)
        {
            try
            {
                var dialogResult = await _dialogHostService.ShowConfirmDialog("提示", $"确认删除备忘录:{memo.Title} ?");
                if (dialogResult.Result != Prism.Services.Dialogs.ButtonResult.OK) return;

                //UpdateLoading(true);
                var deleteResult = await _memoService.DeleteAsync(memo.Id);
                if (deleteResult is not null)
                {
                    var model = Memos.FirstOrDefault(t => t.Id.Equals(memo.Id));
                    if (model != null)
                        Memos.Remove(model);
                    Aggregator.SendMessage($"待办事项{memo.Title}已删除!");
                }
                deleteResult = await _memoService.DeleteAsync(memo.Id);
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

        private Memo _currentMemo;

        /// <summary>
        /// 编辑选中/新增时对象
        /// </summary>
        public Memo CurrentMemo
        {
            get { return _currentMemo; }
            set { _currentMemo = value; RaisePropertyChanged(); }
        }

        /// <summary>
        /// 添加待办
        /// </summary>
        private void Add()
        {
            CurrentMemo = new Memo();
            IsRightDrawerOpen = true;
        }

        private async void Selected(Memo obj)
        {
            try
            {
                //UpdateLoading(true);
                var memoResult = await _memoService.GetFirstOfDefaultAsync(obj.Id);
                if (memoResult is not null)
                {
                    CurrentMemo = memoResult;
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
            if (string.IsNullOrWhiteSpace(CurrentMemo.Title) ||
                string.IsNullOrWhiteSpace(CurrentMemo.Content))
                return;

            //UpdateLoading(true);

            try
            {
                if (CurrentMemo.Id > 0)
                {
                    var updateResult = await _memoService.UpdateAsync(CurrentMemo);
                    if (updateResult is not null)
                    {
                        var memo = Memos.FirstOrDefault(t => t.Id == CurrentMemo.Id);
                        if (memo != null)
                        {   
                            memo.Title = CurrentMemo.Title;
                            memo.Content = CurrentMemo.Content;
                            memo.UpdateDate = DateTime.Now;
                        }
                    }
                    IsRightDrawerOpen = false;
                }
                else
                {
                    var addResult = await _memoService.AddAsync(CurrentMemo);
                    if (addResult is not null)
                    {
                        Memos.Add(addResult);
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
        public DelegateCommand<Memo> SelectedCommand { get; private set; }
        public DelegateCommand<Memo> DeleteCommand { get; private set; }

        private ObservableCollection<Memo> _memos;
        private readonly IMemoService _memoService;

        public ObservableCollection<Memo> Memos
        {
            get { return _memos; }
            set { _memos = value; RaisePropertyChanged(); }
        }

        /// <summary>
        /// 获取数据
        /// </summary>
        async void GetDataAsync()
        {
            //UpdateLoading(true);

            int Status = SelectedIndex == 0 ? -1 : SelectedIndex == 2 ? 1 : 0;

            var memoResult = await _memoService.GetAllAsync(new PagingParameter()
            {
                PageIndex = 0,
                PageSize = 100,
                Search = Search,
            });

            if (memoResult is not null)
            {
                Memos.Clear();
                foreach (var item in memoResult)
                {
                    Memos.Add(item);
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
