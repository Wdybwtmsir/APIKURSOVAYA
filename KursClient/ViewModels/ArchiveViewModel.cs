using KursClient.Models;
using KursClient.Services;
using KursClient.Utils;
using KursClient.Views;
using KursProjectISP31.Utills;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace KursClient.ViewModels
{
    public class ArchiveViewModel : ViewModelBase
    {
        private ArchiveService archiveService;
        private ObservableCollection<Archive> archiveList;
        public ObservableCollection<Archive> ArchiveList
        {
            get { return archiveList; }
            set
            {
                if (archiveList != value)
                {
                    archiveList = value;
                    OnPropertyChanged(nameof(ArchiveList));
                }
            }
        }
        public ArchiveViewModel()
        {
            archiveService = new ArchiveService();
            Load();
        }
        private void Load()
        {
            try
            {
                ArchiveList = null!;
                Task<List<Archive>> task = Task.Run(() => archiveService.GetAll());
                ArchiveList = new ObservableCollection<Archive>(task.Result);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private RelayCommand addCommand;
        public RelayCommand AddCommand
        {
            get
            {
                return addCommand ??
                  (addCommand = new RelayCommand(async obj =>
                  {
                      try
                      {
                          AddEditArchiv window = new AddEditArchiv(new Archive());
                          if (window.ShowDialog() == true)
                          {
                              Archive archiv = new Archive();
                              archiv.FirstName = window.Archiv.FirstName;
                              archiv.LastName = window.Archiv.LastName;
                              archiv.SurName = window.Archiv.SurName;
                              archiv.NumbersOfClientRegistration = window.Archiv.NumbersOfClientRegistration;
                              archiv.TypeOfDocument = window.Archiv.TypeOfDocument;
                              archiv.SerialAndNumberOfPasport = window.Archiv.SerialAndNumberOfPasport;
                              archiv.BirthDay = window.Archiv.BirthDay;
                              archiv.Sex = window.Archiv.Sex;
                              archiv.HomeAddress = window.Archiv.HomeAddress;
                              archiv.IdClient = window.Archiv.IdClient;
                              await archiveService.Add(archiv);
                              Load();
                          }
                      }
                      catch { }
                  }));
            }
        }

    }
}