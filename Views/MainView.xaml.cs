using MaterialDesignThemes.Wpf;
using Prism.Events;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using Typhoon.Workbench.Common;
using Typhoon.Workbench.Common.Extensions;
using Typhoon.Workbench.Models;

namespace Typhoon.Workbench.Views
{
    /// <summary>
    /// Interaction logic for MainView.xaml
    /// </summary>
    public partial class MainView : Window
    {
        private readonly IDialogHostService _dialogHostService;
        private NotifyIcon _notifyIcon = null;
        public NotifyIcon NotifyIcon
        {
            get { return _notifyIcon; }
        }

        public MainView(IEventAggregator eventAggregator, IDialogHostService dialogHostService)
        {
            _dialogHostService = dialogHostService;
            InitializeComponent();
            InitializeNotifyIcon();

            this.MaxHeight = SystemParameters.MaximizedPrimaryScreenHeight;

            Snackbar.MessageQueue.Enqueue("Welcome back to workbench!");

            eventAggregator.RegisterMessage(args =>
            {
                Snackbar.MessageQueue.Enqueue(args.Message);
            });

            eventAggregator.RegisterMessage(args =>
            {
                if (args.Model is Schedule shedule)
                    _ = _dialogHostService.ShowConfirmDialog(shedule.Title, shedule.Content, "Root");
            }, filterName: "Alarm");

            btnMin.Click += (s, e) => { this.WindowState = WindowState.Minimized; };
            btnMax.Click += (s, e) =>
            {
                if (this.WindowState == WindowState.Maximized)
                {
                    this.WindowState = WindowState.Normal;
                    btnMax.Content = new PackIcon() { Kind = PackIconKind.WindowMaximize };
                }
                else
                {
                    this.WindowState = WindowState.Maximized;
                    btnMax.Content = new PackIcon() { Kind = PackIconKind.WindowRestore };
                }
            };
            btnClose.Click += (s, e) =>
            {
                //this.Close(); 
                //minimize to sys tray instead
                WindowState = WindowState.Minimized;
                ShowInTaskbar = false;
            };
            ColorZone.MouseMove += (s, e) =>
            {
                if (e.LeftButton == MouseButtonState.Pressed)
                    DragMove();
            };
            ColorZone.MouseDoubleClick += (s, e) =>
            {
                if (this.WindowState == WindowState.Maximized)
                {
                    this.WindowState = WindowState.Normal;
                    btnMax.Content = new PackIcon() { Kind = PackIconKind.WindowMaximize };
                }
                else
                {
                    this.WindowState = WindowState.Maximized;
                    btnMax.Content = new PackIcon() { Kind = PackIconKind.WindowRestore };
                }
            };
            menuBar.SelectionChanged += (s, e) =>
            {
                drawerHost.IsLeftDrawerOpen = false;
            };
            _notifyIcon.MouseClick += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    if (WindowState == WindowState.Minimized)
                    {
                        WindowState = WindowState.Normal;
                        ShowInTaskbar = true;
                        Activate();
                    }
                    else
                    {
                        WindowState = WindowState.Minimized;
                        ShowInTaskbar = false;
                    }
                }
                else if (e.Button == MouseButtons.Right)
                {
                    MenuItem menuItemShow = new();
                    menuItemShow.Header = "显示";
                    MenuItem menuItemHide = new();
                    menuItemHide.Header = "隐藏";
                    MenuItem menuItemExit = new();
                    menuItemExit.Header = "退出";

                    menuItemShow.Click += (s, e) =>
                    {
                        this.WindowState = WindowState.Normal;
                        ShowInTaskbar = true;
                        Activate();
                    };

                    menuItemHide.Click += (s, e) =>
                    {
                        this.WindowState = WindowState.Minimized;
                        ShowInTaskbar = false;
                    };

                    menuItemExit.Click += (s, e) =>
                    {
                        this.Close();
                    };

                    ContextMenu notifyIconMenu = new ContextMenu();
                    notifyIconMenu.ItemContainerStyle = default;
                    notifyIconMenu.Items.Add(menuItemShow);
                    notifyIconMenu.Items.Add(menuItemHide);
                    notifyIconMenu.Items.Add(menuItemExit);
                    notifyIconMenu.IsOpen = true;
                }
            };
        }

        private void InitializeNotifyIcon()
        {
            _notifyIcon = new();
            _notifyIcon.Icon = new System.Drawing.Icon("Resources/logo.ico");
            _notifyIcon.Text = "Workbench";
            _notifyIcon.Visible = true;

        }
        protected override void OnClosing(CancelEventArgs e)
        {
            _notifyIcon.Visible = false;
        }
    }
}

