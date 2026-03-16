using OpticsClient.Commands;
using OpticsClient.Models;
using OpticsClient.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;

namespace OpticsClient.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly UdpClientService _udpService;
        private ObservableCollection<Optics> _optics;

        public ObservableCollection<Optics> Optics
        {
            get => _optics;
            set
            {
                _optics = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand LoadCommand { get; }
        public RelayCommand SaveCommand { get; }

        public MainViewModel()
        {
            _udpService = new UdpClientService();
            Optics = new ObservableCollection<Optics>();
            LoadCommand = new RelayCommand(async _ => await LoadAsync());
            SaveCommand = new RelayCommand(async _ => await SaveAsync());
        }

        private async Task LoadAsync()
        {
            try
            {
                var records = await _udpService.GetAllRecordsAsync();
                Optics.Clear();
                foreach (var item in records)
                    Optics.Add(item);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private async Task SaveAsync()
        {
            try
            {
                var result = await _udpService.ReplaceAllRecordsAsync(Optics.ToList());
                MessageBox.Show(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}