using Prism.DryIoc;
using Prism.Ioc;
using System.Windows;
using Typhoon.Workbench.Views;
using Typhoon.Workbench.Common;
using Typhoon.Workbench.Services;
using Typhoon.Workbench.ViewModels;
using System.Threading;
using System;

namespace Typhoon.Workbench
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        private static Mutex _mutex;
        protected override Window CreateShell()
        {
            return Container.Resolve<MainView>();
        }

        protected override void OnInitialized()
        {
            _mutex = new Mutex(true, "Typhoon.Workbench", out bool ret);
            if (!ret)
            {
                //MessageBox.Show("Workbench 已运行！");
                //Environment.Exit(0);
                App.Current.MainWindow.Close();
            }

            if (App.Current.MainWindow.DataContext is IConfigureService service)
            {
                service.Configure();
            }

            base.OnInitialized();

        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.Register<IToDoService, ToDoService>();
            containerRegistry.Register<IMemoService, MemoService>();
            containerRegistry.Register<IDialogHostService, DialogHostService>();
            containerRegistry.Register<ISettingService, SettingService>();

            containerRegistry.RegisterForNavigation<AddOrUpdateToDoView, AddOrUpdateToDoViewModel>();
            containerRegistry.RegisterForNavigation<AddOrUpdateMemoView, AddOrUpdateMemoViewModel>();

            containerRegistry.RegisterForNavigation<IndexView>();
            containerRegistry.RegisterForNavigation<ToDoView>();
            containerRegistry.RegisterForNavigation<MemoView>();
            containerRegistry.RegisterForNavigation<MessageView>();
            containerRegistry.RegisterForNavigation<SettingsView, SettingsViewModel>();
            containerRegistry.RegisterForNavigation<SkinView>();
            containerRegistry.RegisterForNavigation<SystemSettingView>();
            containerRegistry.RegisterForNavigation<AboutView>();
        }
    }
}
