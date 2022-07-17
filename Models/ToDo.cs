using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace Typhoon.Workbench.Models
{
    public class ToDo : BindableBase
    {
        public int Id { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime UpdateDate { get; set; }
        [NotMapped]
        public DispatcherTimer AlarmTimer { get; set; }

        private string _title;
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        private string _content;
        public string Content
        {
            get { return _content; }
            set { SetProperty(ref _content, value); }
        }

        private int _status;
        public int Status
        {
            get { return _status; }
            set { SetProperty(ref _status, value); }
        }

        private DateTime _plannedDate;
        public DateTime PlannedDate
        {
            get { return _plannedDate; }
            set { SetProperty(ref _plannedDate, value); }
        }

        private DateTime _completedDate;
        public DateTime CompletedDate
        {
            get { return _completedDate; }
            set { SetProperty(ref _completedDate, value); }
        }

        private bool _enableAlarm;
        public bool EnableAlarm
        {
            get { return _enableAlarm; }
            set { SetProperty(ref _enableAlarm, value); }
        }

        
    }
}
