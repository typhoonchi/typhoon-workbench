using Prism.DryIoc;
using Prism.Ioc;
using System.Windows;
using Typhoon.Workbench.Views;
using Typhoon.Workbench.Common;
using Typhoon.Workbench.Services;
using Typhoon.Workbench.ViewModels;

namespace Typhoon.Workbench
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        protected override Window CreateShell()
        {
            return Container.Resolve<MainView>();
        }

        protected override void OnInitialized()
        {
            if (App.Current.MainWindow.DataContext is IConfigureService service)
            {
                service.Configure();
            }

            base.OnInitialized();

        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.Register<IToDoService,ToDoService>();
            containerRegistry.Register<IMemoService,MemoService>();
            containerRegistry.Register<IDialogHostService, DialogHostService>();

            containerRegistry.RegisterForNavigation<AddOrUpdateToDoView, AddOrUpdateToDoViewModel>();
            containerRegistry.RegisterForNavigation<AddOrUpdateMemoView, AddOrUpdateMemoViewModel>();

            containerRegistry.RegisterForNavigation<IndexView>();
            containerRegistry.RegisterForNavigation<ToDoView>();
            containerRegistry.RegisterForNavigation<MemoView>();
            containerRegistry.RegisterForNavigation<MessageView>();
            containerRegistry.RegisterForNavigation<SettingsView, SettingsViewModel>();
            containerRegistry.RegisterForNavigation<SkinView>();
            containerRegistry.RegisterForNavigation<SystemSettingView>();


        }
    }
}
