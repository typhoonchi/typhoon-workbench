using Prism.Ioc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Typhoon.ToDo.ViewModels
{
    public class IndexViewModel : NavigationViewModel
    {
        public IndexViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
        }
    }
}
