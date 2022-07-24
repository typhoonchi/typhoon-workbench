using MaterialDesignColors;
using MaterialDesignColors.ColorManipulation;
using MaterialDesignThemes.Wpf;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using Typhoon.Workbench.Common;
using Typhoon.Workbench.Common.Extensions;

namespace Typhoon.Workbench.ViewModels
{
    public class SkinViewModel:BindableBase
    {

        public IEnumerable<ISwatch> Swatches { get; } = SwatchHelper.Swatches;
        public DelegateCommand<object> ChangeHueCommand { get;private set; }
        public bool IsDarkTheme 
        { 
            get => _isDarkTheme; 
            set
            {
                if (SetProperty(ref _isDarkTheme, value))
                    ModifyTheme(theme => theme.SetBaseTheme(value ? Theme.Dark : Theme.Light));
            }
        }

        private readonly PaletteHelper _paletteHelper = new PaletteHelper();

        public SkinViewModel()
        {
            ChangeHueCommand = new(ChangeHue);

            ITheme theme = _paletteHelper.GetTheme();
            _isDarkTheme = theme.GetBaseTheme() == BaseTheme.Dark;
        }

        private bool _isDarkTheme;

        private void ChangeHue(object obj)
        {
            var hue=(Color)obj;
            ITheme theme = _paletteHelper.GetTheme();
            theme.SetPrimaryColor(hue);
            _paletteHelper.SetTheme(theme);
        }

        private static void ModifyTheme(Action<ITheme> modificationAction)
        {
            var palletHelper = new PaletteHelper();
            var theme = palletHelper.GetTheme();
            modificationAction?.Invoke(theme);
            palletHelper.SetTheme(theme);
        }
    }
}
