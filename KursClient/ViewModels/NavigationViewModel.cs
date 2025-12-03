using System.Windows.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using KursProjectISP31.Utills;
using KursClient.Views;

namespace KursClient.ViewModels
{
    public class NavigationViewModel : ViewModelBase
    {
        private object _currentView;
        public object CurrentView
        {
            get { return _currentView; }
            set { _currentView = value; OnPropertyChanged(); }
        }
        public ICommand HomeCommand { get; set; }
        public ICommand ArchiveCommand { get; set; }
        private void HomeView(object obj) => CurrentView = new HomeViewModel();
        private void ArchiveView(object obj) => CurrentView = new ArchiveViewModel();
        public NavigationViewModel()
        {
            HomeCommand = new RelayCommand(HomeView);
            ArchiveCommand = new RelayCommand(ArchiveView);
            CurrentView = new HomeViewModel();
        }
    }
}