using Prism.Commands;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Typhoon.ToDo.ViewModels
{
    public class IndexViewModel : NavigationViewModel
    {
        //private readonly IToDoService _toDoService;
        //private readonly IMemoService _memoService;
        //private readonly IDialogHostService _dialog;
        private readonly IRegionManager _regionManager;
        public IndexViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
        }
    }
}
