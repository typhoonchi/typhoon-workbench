using MaterialDesignThemes.Wpf;
using Prism.Commands;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Media;
using Typhoon.Workbench.Common;
using Typhoon.Workbench.Common.Extensions;
using Typhoon.Workbench.Models;
using Typhoon.Workbench.Services;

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
        private readonly PaletteHelper _paletteHelper = new();
        private int _selectedIndex = 0;
        private MenuBar _selectedItem = null;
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
        public int SelectedIndex
        {
            get { return _selectedIndex; }
            set { SetProperty(ref _selectedIndex, value); }
        }

        public MenuBar SelectedItem
        {
            get { return _selectedItem; }
            set { SetProperty(ref _selectedItem, value); }
        }

        public ObservableCollection<MenuBar> MenuBars
        {
            get { return _menuBars; }
            set { _menuBars = value; RaisePropertyChanged(); }
        }
        public MainViewModel(IContainerProvider containerProvider, IRegionManager regionManager,ISettingService settingService)
        {
            ITheme theme = _paletteHelper.GetTheme();
            AppSettings appSettings = new()
            {
                IsDarkTheme = theme.GetBaseTheme() == BaseTheme.Dark,
                PrimaryColor = theme.PrimaryMid.Color.ToString(),
                SecondaryColor = theme.SecondaryMid.Color.ToString()
            };
            //settingService.SaveSettings(appSettings);
            appSettings = settingService.LoadSettings();
            if(appSettings is not null)
            {
                if(!appSettings.IsInherit)
                    theme.SetBaseTheme(appSettings.IsDarkTheme ? Theme.Dark : Theme.Light);
                theme.SetPrimaryColor((Color)ColorConverter.ConvertFromString(appSettings.PrimaryColor));
                theme.SetSecondaryColor((Color)ColorConverter.ConvertFromString(appSettings.SecondaryColor));
                if (theme is Theme internalTheme)
                {
                    if(appSettings.IsColorAdjusted)
                    {
                        internalTheme.ColorAdjustment = new ColorAdjustment()
                        {
                            DesiredContrastRatio = 4.5f,
                        };
                       
                    }
                    
                }
                _paletteHelper.SetTheme(theme);
            }
            
            _menuBars = new();
            NavigateCommand = new(Navigate);
            GoHomeCommand = new(() =>
            {
                _regionManager.Regions[PrismManager.MainViewRegionName].RequestNavigate("IndexView", callback =>
                {
                    _regionNavigationJournal = callback.Context.NavigationService.Journal;
                    SelectedIndex = 0;
                });
            });
            GoBackCommand = new(() =>
            {
                if (_regionNavigationJournal != null && _regionNavigationJournal.CanGoBack)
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
            _menuBars.Add(new MenuBar() { Icon = "FormatListChecks", Title = "待办", NameSpace = "ScheduleView" });
            _menuBars.Add(new MenuBar() { Icon = "NoteTextOutline", Title = "备忘录", NameSpace = "MemoView" });
            _menuBars.Add(new MenuBar() { Icon = "Cog", Title = "设置", NameSpace = "SettingsView" });
        }

        private void Navigate(MenuBar obj)
        {
            if (obj == null || string.IsNullOrWhiteSpace(obj.NameSpace))
                return;

            _regionManager.Regions[PrismManager.MainViewRegionName].RequestNavigate(obj.NameSpace, callback =>
            {
                _regionNavigationJournal = callback.Context.NavigationService.Journal;
            });

        }
    }
}
