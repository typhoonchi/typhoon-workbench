using Prism.Commands;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Typhoon.Workbench.Common;
using Typhoon.Workbench.Common.Extensions;

namespace Typhoon.Workbench.ViewModels
{
    public class MainViewModel : BindableBase, IConfigureService
    {
        public DelegateCommand<MenuBar> NavigateCommand { get; private set; }
        public DelegateCommand GoHomeCommand { get; private set; }
        public DelegateCommand GoBackCommand { get; private set; }
        public DelegateCommand GoForwardCommand { get; private set; }
        public DelegateCommand LoginOutCommand { get; private set; }

        private string _title = "Typhoon.Workbench";
        private string _userName = AppSession.UserName;
        private ObservableCollection<MenuBar> _menuBars;
        private readonly IContainerProvider _containerProvider;
        private readonly IRegionManager _regionManager;
        private IRegionNavigationJournal _regionNavigationJournal;

        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }
        public string UserName
        {
            get { return _userName; }
            set { SetProperty(ref _userName, value); }
        }
        public ObservableCollection<MenuBar> MenuBars
        {
            get { return _menuBars; }
            set { _menuBars = value; RaisePropertyChanged(); }
        }
        public MainViewModel(IContainerProvider containerProvider,IRegionManager regionManager)
        {
            _menuBars = new();
            NavigateCommand = new(Navigate);
            GoHomeCommand = new(() =>
            {
                _regionManager.Regions[PrismManager.MainViewRegionName].RequestNavigate("IndexView", back =>
                {
                    _regionNavigationJournal = back.Context.NavigationService.Journal;
                });
            });
            GoBackCommand = new(() =>
            {
                if(_regionNavigationJournal != null && _regionNavigationJournal.CanGoBack)
                {
                    _regionNavigationJournal.GoBack();
                }
            });
            GoForwardCommand = new(() =>
            {
                if (_regionNavigationJournal != null && _regionNavigationJournal.CanGoForward)
                {
                    _regionNavigationJournal.GoForward();
                }
            });

            LoginOutCommand = new(() =>
            {
                App.Current.MainWindow.Close();
                
            });
            _containerProvider = containerProvider;
            _regionManager = regionManager;
        }

        public void Configure()
        {
            CreateMenuBar();
            _regionManager.Regions[PrismManager.MainViewRegionName].RequestNavigate("IndexView");
        }

        /// <summary>
        /// 初始化菜单条
        /// </summary>
        private void CreateMenuBar()
        {
            _menuBars.Add(new MenuBar() { Icon = "Home", Title = "首页", NameSpace = "IndexView" });
            _menuBars.Add(new MenuBar() { Icon = "NotebookOutline", Title = "待办事项", NameSpace = "ToDoView" });
            _menuBars.Add(new MenuBar() { Icon = "NotebookPlus", Title = "备忘录", NameSpace = "MemoView" });
            _menuBars.Add(new MenuBar() { Icon = "Cog", Title = "设置", NameSpace = "SettingsView" });
        }

        private void Navigate(MenuBar obj)
        {
            if (obj == null || string.IsNullOrWhiteSpace(obj.NameSpace))
                return;

            _regionManager.Regions[PrismManager.MainViewRegionName].RequestNavigate(obj.NameSpace, back =>
            {
                _regionNavigationJournal = back.Context.NavigationService.Journal;
            });
        }
    }
}
