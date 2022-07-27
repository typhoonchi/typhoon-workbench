using Prism.Commands;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Typhoon.Workbench.Common;
using Typhoon.Workbench.Common.Extensions;

namespace Typhoon.Workbench.ViewModels
{
    public class SettingsViewModel:NavigationViewModel
    {
        public DelegateCommand<MenuBar> NavigateCommand { get; set; } 
        private readonly IRegionManager _regionManager;

        public SettingsViewModel(IRegionManager regionManager, IContainerProvider containerProvider):base(containerProvider)
        {
            _regionManager = regionManager;
            NavigateCommand = new DelegateCommand<MenuBar>(Navigate);
            MenuBars = new();
            CreateMenuBars();
        }

        private void Navigate(MenuBar obj)
        {
            if (obj == null || string.IsNullOrEmpty(obj.NameSpace))
                return;

            _regionManager.Regions[PrismManager.SettingsViewRegionName].RequestNavigate(obj.NameSpace);
        }

        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            //首次进入设置页面，默认打开SkinView
            if(!_regionManager.Regions[PrismManager.SettingsViewRegionName].Views.Any())
                _regionManager.Regions[PrismManager.SettingsViewRegionName].RequestNavigate("SkinView");
            base.OnNavigatedTo(navigationContext);
        }

        private ObservableCollection<MenuBar> menuBars;

        public ObservableCollection<MenuBar> MenuBars 
        {
            get { return menuBars; } 
            set { menuBars = value; RaisePropertyChanged(); }
        }

        private void CreateMenuBars()
        {
            MenuBars.Add(new MenuBar() { Icon = "Palette", Title = "个性化", NameSpace = "SkinView" });
            MenuBars.Add(new MenuBar() { Icon = "Cog", Title = "系统设置", NameSpace = "SystemSettingView" });
            MenuBars.Add(new MenuBar() { Icon = "Information", Title = "关于更多", NameSpace = "AboutView" });
        }
    }
}
