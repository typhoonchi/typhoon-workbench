using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Typhoon.Workbench.Models;

namespace Typhoon.Workbench.Services
{
    public interface ISettingService
    {
        public AppSettings LoadSettings();
        public AppSettings SaveSettings(AppSettings appSettings);
        public AppSettings SaveSettings(ITheme theme);
    }
}
