using System.Windows;
using System.Windows.Input;
using Prism.Events;
using Typhoon.Workbench.Common.Extensions;

namespace Typhoon.Workbench.Views
{
    /// <summary>
    /// Interaction logic for MainView.xaml
    /// </summary>
    public partial class MainView : Window
    {
        //private readonly IDialogHostService dialogHostService;

        public MainView(IEventAggregator eventAggregator)
        {
            InitializeComponent();

            Snackbar.MessageQueue.Enqueue("Welcome back to workbench!");
            eventAggregator.RegisterMessage(args =>
            {
                Snackbar.MessageQueue.Enqueue(args.Message);
            });

            btnMin.Click += (s, e) => { this.WindowState = WindowState.Minimized; };
            btnMax.Click += (s, e) =>
            {
                if (this.WindowState == WindowState.Maximized)
                    this.WindowState = WindowState.Normal;
                else
                    this.WindowState = WindowState.Maximized;
            };
            btnClose.Click += (s, e) => { this.Close(); };
            ColorZone.MouseMove += (s, e) =>
            {
                if (e.LeftButton == MouseButtonState.Pressed)
                    DragMove();
            };
            ColorZone.MouseDoubleClick += (s, e) =>
            {
                if (this.WindowState == WindowState.Maximized)
                    this.WindowState = WindowState.Normal;
                else
                    this.WindowState = WindowState.Maximized;
            };
            menuBar.SelectionChanged += (s, e) =>
            {
                drawerHost.IsLeftDrawerOpen = false;
            };
        }
    }
}

