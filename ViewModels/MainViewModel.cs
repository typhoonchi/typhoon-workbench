using Prism.Mvvm;

namespace Typhoon.ToDo.ViewModels
{
    public class MainViewModel : BindableBase
    {
        private string _title = "Typhoon.ToDo";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        public MainViewModel()
        {

        }
    }
}
