using Prism.DryIoc;
using Prism.Ioc;
using System.Windows;
using Typhoon.ToDo.Views;
using Typhoon.ToDo.Common;

namespace Typhoon.ToDo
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
            containerRegistry.RegisterForNavigation<IndexView>();
            containerRegistry.RegisterForNavigation<ToDoView>();
        }
    }
}
