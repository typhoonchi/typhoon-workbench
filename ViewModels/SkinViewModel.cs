using MaterialDesignColors;
using MaterialDesignColors.ColorManipulation;
using MaterialDesignThemes.Wpf;
using Microsoft.Win32;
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
using Typhoon.Workbench.Services;

namespace Typhoon.Workbench.ViewModels
{
    public class SkinViewModel : BindableBase
    {

        public IEnumerable<ISwatch> Swatches { get; } = SwatchHelper.Swatches;
        public DelegateCommand<object> ChangeHueCommand { get; private set; }
        public DelegateCommand<object> ChangeSchemeCommand { get; private set; }
        public bool IsDarkTheme
        {
            get => _isDarkTheme;
            set
            {
                if (SetProperty(ref _isDarkTheme, value))
                    ModifyTheme(theme => theme.SetBaseTheme(value ? Theme.Dark : Theme.Light));
            }
        }
        public bool IsInherit
        {
            get => _isInherit;
            set
            {
                if (SetProperty(ref _isInherit, value))
                    ModifyTheme(theme =>
                    {
                        if (!_isInherit)
                            theme.SetBaseTheme(_isDarkTheme ? Theme.Dark : Theme.Light);
                        else
                        {
                            theme.SetBaseTheme(GetSystemTheme() == BaseTheme.Dark ? Theme.Dark : Theme.Light);
                        }
                    });
            }
        }
        public bool IsColorAdjusted
        {
            get => _isColorAdjusted;
            set
            {
                if (SetProperty(ref _isColorAdjusted, value))
                {
                    ModifyTheme(theme =>
                    {
                        if (theme is Theme internalTheme)
                        {
                            internalTheme.ColorAdjustment = value
                                ? new ColorAdjustment
                                {
                                    DesiredContrastRatio = _desiredContrastRatio,
                                    Contrast = _contrastValue,
                                    Colors = _colorSelectionValue
                                }
                                : null;
                        }
                    });
                }
            }
        }
        public ColorScheme ActiveColorScheme
        {
            get => _activeColorScheme;
            set
            {
                if (SetProperty(ref _activeColorScheme, value))
                {
                }
            }
        }
        public Color? SelectedColor
        {
            get => _selectedColor;
            set
            {
                if (SetProperty(ref _selectedColor, value))
                {
                    //Custom color case
                    //var currentSchemeColor = ActiveColorScheme switch
                    //{
                    //    ColorScheme.Primary => _primaryColor,
                    //    ColorScheme.Secondary => _secondaryColor,
                    //    ColorScheme.PrimaryForeground => _primaryForegroundColor,
                    //    ColorScheme.SecondaryForeground => _secondaryForegroundColor,
                    //    _ => throw new NotSupportedException($"{ActiveColorScheme} is not a handled ColorScheme... ")
                    //};
                    
                    //if (_selectedColor != currentSchemeColor && value is Color color)
                    //{
                    //    ChangeCustomColor(color);
                    //}
                }
            }
        }
        

        public SkinViewModel(ISettingService settingService)
        {
            _paletteHelper = new();
            _settingService = settingService;
            ChangeHueCommand = new(ChangeHue);
            ChangeSchemeCommand = new(ChangeScheme);
            ITheme theme = _paletteHelper.GetTheme();
            _isDarkTheme = theme.GetBaseTheme() == BaseTheme.Dark;
            _activeColorScheme = ColorScheme.Primary;
            _primaryColor = theme.PrimaryMid.Color;
            _primaryForegroundColor = theme.PrimaryMid.GetForegroundColor();
            _secondaryColor = theme.SecondaryMid.Color;
            _secondaryForegroundColor = theme.SecondaryMid.GetForegroundColor();
            if (theme is Theme internalTheme)
            {
                _isColorAdjusted = internalTheme.ColorAdjustment is not null;

                var colorAdjustment = internalTheme.ColorAdjustment ?? new ColorAdjustment();
                _desiredContrastRatio = colorAdjustment.DesiredContrastRatio;
                _contrastValue = colorAdjustment.Contrast;
                _colorSelectionValue = colorAdjustment.Colors;
            }
        }

        private readonly PaletteHelper _paletteHelper;
        private readonly ISettingService _settingService;
        private bool _isDarkTheme;
        private bool _isInherit;
        private bool _isColorAdjusted;
        private ColorScheme _activeColorScheme;
        private Color? _selectedColor;
        private Color? _primaryColor;
        private Color? _secondaryColor;
        private Color? _primaryForegroundColor;
        private Color? _secondaryForegroundColor;

        private float _desiredContrastRatio = 4.5f;
        private Contrast _contrastValue;
        private ColorSelection _colorSelectionValue;

        private void ChangeHue(object color)
        {
            var targetColor = (Color)color;
            SelectedColor = targetColor;
            ITheme theme = _paletteHelper.GetTheme();
            if (_activeColorScheme == ColorScheme.Primary)
            {
                theme.SetPrimaryColor(targetColor);
                _primaryColor = targetColor;
                _primaryForegroundColor = _paletteHelper.GetTheme().PrimaryMid.GetForegroundColor();
            }
            else if (_activeColorScheme == ColorScheme.Secondary)
            {
                theme.SetSecondaryColor(targetColor);
                _secondaryColor = targetColor;
                _secondaryForegroundColor = _paletteHelper.GetTheme().SecondaryMid.GetForegroundColor();
            }
            else if(_activeColorScheme == ColorScheme.PrimaryForeground)
            {
                theme.PrimaryLight = new ColorPair(theme.PrimaryLight.Color, targetColor);
                theme.PrimaryMid = new ColorPair(theme.PrimaryMid.Color, targetColor);
                theme.PrimaryDark = new ColorPair(theme.PrimaryDark.Color, targetColor);
                _secondaryForegroundColor = targetColor;
            }
            else if(_activeColorScheme == ColorScheme.SecondaryForeground)
            {
                theme.SecondaryLight = new ColorPair(theme.SecondaryLight.Color, targetColor);
                theme.SecondaryMid = new ColorPair(theme.SecondaryMid.Color, targetColor);
                theme.SecondaryDark = new ColorPair(theme.SecondaryDark.Color, targetColor);
                _secondaryForegroundColor = targetColor;
            }

            _paletteHelper.SetTheme(theme);
            _settingService.SaveSettings(theme);
        }

        private void ChangeScheme(object scheme)
        {
            ActiveColorScheme = (ColorScheme)scheme;

            SelectedColor = ActiveColorScheme switch
            {
                ColorScheme.Primary => _primaryColor,
                ColorScheme.Secondary => _secondaryColor,
                ColorScheme.PrimaryForeground => _primaryForegroundColor,
                ColorScheme.SecondaryForeground => _secondaryForegroundColor,
                _ => throw new NotImplementedException(),
            };

        }

        private void ModifyTheme(Action<ITheme> modificationAction)
        {
            var theme = _paletteHelper.GetTheme();
            modificationAction?.Invoke(theme);
            _paletteHelper.SetTheme(theme);
            _settingService.SaveSettings(theme);
        }

        public static BaseTheme? GetSystemTheme()
        {
            try
            {
                var registryValue = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme", null);

                if (registryValue is null)
                {
                    return null;
                }

                return Convert.ToBoolean(registryValue) ? BaseTheme.Light : BaseTheme.Dark;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }

    public enum ColorScheme
    {
        Primary,
        Secondary,
        PrimaryForeground,
        SecondaryForeground
    }
}
