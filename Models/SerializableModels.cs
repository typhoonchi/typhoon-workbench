using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Typhoon.Workbench.Models;

[Serializable]
public class ScheduleDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public int Status { get; set; }
    public bool EnableAlarm { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime UpdateDate { get; set; }
    public DateTime PlannedDate { get; set; }
    public DateTime CompletedDate { get; set; }
}

[Serializable]
public class MemoDto 
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public int Status { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime UpdateDate { get; set; }
}

[Serializable]
public class ThemeDto
{
    public bool IsInherit { get; set; }
    public bool IsDarkTheme { get; set; }
    public string BaseTheme { get; set; }
    public string PrimaryColor { get; set; }
    public string SecondaryColor { get; set; }
    public bool IsColorAdjusted { get; set; }

}