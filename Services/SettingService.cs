using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Typhoon.Workbench.Models;

namespace Typhoon.Workbench.Services;

public class SettingService : ISettingService
{
    public AppSettings LoadSettings()
    {
        XmlSerializer serializer = new(typeof(ThemeDto));
        try
        {
            using System.IO.FileStream stream = new("appsettings.xml", System.IO.FileMode.Open);
            ThemeDto themeDto = (ThemeDto)serializer.Deserialize(stream);
            AppSettings appSettings = new()
            {
                IsInherit = themeDto.IsInherit,
                IsDarkTheme = themeDto.IsDarkTheme,
                PrimaryColor = themeDto.PrimaryColor,
                SecondaryColor = themeDto.SecondaryColor,
                IsColorAdjusted = themeDto.IsColorAdjusted,
            };
            return appSettings;
        }
        catch (Exception)
        {
            return null;
        }
    }

    public AppSettings SaveSettings(AppSettings appSettings)
    {
        ThemeDto themeDto = new()
        {
            IsInherit = appSettings.IsInherit,
            IsDarkTheme = appSettings.IsDarkTheme,
            PrimaryColor = appSettings.PrimaryColor,
            SecondaryColor = appSettings.SecondaryColor,
            IsColorAdjusted = appSettings.IsColorAdjusted,
        };

        XmlSerializer serializer = new(typeof(ThemeDto));
        try
        {
            using System.IO.FileStream stream = new("appsettings.xml", System.IO.FileMode.Create);
            serializer.Serialize(stream, themeDto);
            return appSettings;
        }
        catch (Exception)
        {
            return null;
        }
    }
    public AppSettings SaveSettings(ITheme theme)
    {
        AppSettings appSettings = new()
        {
            IsDarkTheme = theme.GetBaseTheme() == BaseTheme.Dark,
            PrimaryColor = theme.PrimaryMid.Color.ToString(),
            SecondaryColor = theme.SecondaryMid.Color.ToString(),
            IsColorAdjusted = (theme as Theme).ColorAdjustment is not null,
        };

        return SaveSettings(appSettings);
    }
}
