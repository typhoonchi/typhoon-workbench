using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Typhoon.Workbench.Models
{
    public class AppSettings
    {
        public bool IsInherit { get; set; }
        public bool IsDarkTheme { get; set; }
        public string BaseTheme { get; set; }
        public string PrimaryColor { get; set; }
        public string SecondaryColor { get; set; }
        public bool IsColorAdjusted { get; set; }
    }
}
