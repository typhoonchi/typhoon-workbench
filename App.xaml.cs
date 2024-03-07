using Prism.DryIoc;
using Prism.Ioc;
using System.Windows;
using Typhoon.Workbench.Views;
using Typhoon.Workbench.Common;
using Typhoon.Workbench.Services;
using Typhoon.Workbench.ViewModels;
using System.Threading;
using System;
using System.Runtime.InteropServices;

namespace Typhoon.Workbench
{


    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        #region win32 api
        [DllImport("User32.dll", EntryPoint = "FindWindow")]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("User32.dll", EntryPoint = "SetForegroundWindow")] 
        public static extern IntPtr SetForegroundWindow(IntPtr hwnd);

        [DllImport("User32.dll", EntryPoint = "IsIconic")]
        public static extern bool IsIconic(IntPtr hwnd);

        [DllImport("User32.dll", EntryPoint = "OpenIcon")]
        public static extern IntPtr OpenIcon(IntPtr hwnd);
        #endregion

        private static Mutex _mutex;
        protected override Window CreateShell()
        {
            return Container.Resolve<MainView>();
        }

        protected override void OnInitialized()
        {
            _mutex = new Mutex(true, "Typhoon.Workbench", out bool isNew);
            if (!isNew)
            {
                //MessageBox.Show("Workbench 已运行！");
                //Environment.Exit(0);
                //Active other window
                var other = FindWindow(null, "Typhoon.Workbench");
                if(other != IntPtr.Zero)
                {
                    SetForegroundWindow(other);
                    if (IsIconic(other))
                    {
                        OpenIcon(other);
                    }
                }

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
            containerRegistry.Register<IScheduleService, ScheduleService>();
            containerRegistry.Register<IMemoService, MemoService>();
            containerRegistry.Register<IDialogHostService, DialogHostService>();
            containerRegistry.Register<ISettingService, SettingService>();

            containerRegistry.RegisterForNavigation<AddOrUpdateScheduleView, AddOrUpdateScheduleViewModel>();
            containerRegistry.RegisterForNavigation<AddOrUpdateMemoView, AddOrUpdateMemoViewModel>();

            containerRegistry.RegisterForNavigation<IndexView>();
            containerRegistry.RegisterForNavigation<ScheduleView>();
            containerRegistry.RegisterForNavigation<MemoView>();
            containerRegistry.RegisterForNavigation<MessageView>();
            containerRegistry.RegisterForNavigation<SettingsView, SettingsViewModel>();
            containerRegistry.RegisterForNavigation<SkinView>();
            containerRegistry.RegisterForNavigation<SystemSettingView>();
            containerRegistry.RegisterForNavigation<AboutView>();
        }
    }
}
