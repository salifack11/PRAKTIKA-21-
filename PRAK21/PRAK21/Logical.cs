using PRAK21;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace PRAK21
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Discipline> AllDisciplines { get; set; }

        private ObservableCollection<Discipline> filteredDisciplines;
        public ObservableCollection<Discipline> FilteredDisciplines
        {
            get => filteredDisciplines;
            set { filteredDisciplines = value; OnPropertyChanged(); }
        }

        private Discipline selectedDiscipline;
        public Discipline SelectedDiscipline
        {
            get => selectedDiscipline;
            set { selectedDiscipline = value; OnPropertyChanged(); }
        }

    
        private string newDisciplineName;
        public string NewDisciplineName
        {
            get => newDisciplineName;
            set { newDisciplineName = value; OnPropertyChanged(); }
        }

        private string newDisciplineStatus = "False";
        public string NewDisciplineStatus
        {
            get => newDisciplineStatus;
            set { newDisciplineStatus = value; OnPropertyChanged(); }
        }

 
        public bool FilterAll { get; set; } = true;
        public bool FilterPassed { get; set; }
        public bool FilterNotPassed { get; set; }

       
        public RelayCommand AddCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand ChangeStatusCommand { get; }
        public RelayCommand ApplyFilterCommand { get; }

        public MainViewModel()
        {
            AllDisciplines = new ObservableCollection<Discipline>
            {
                new Discipline { Name = "Прога", IsPassed = false },
                new Discipline { Name = "Матан", IsPassed = true },
                new Discipline { Name = "История", IsPassed = false },
                new Discipline { Name = "Физ-ра", IsPassed = true }
            };

            FilteredDisciplines = new ObservableCollection<Discipline>(AllDisciplines);

            AddCommand = new RelayCommand(_ => AddDiscipline());
            DeleteCommand = new RelayCommand(_ => DeleteDiscipline(), _ => SelectedDiscipline != null);
            ChangeStatusCommand = new RelayCommand(_ => ChangeStatus(), _ => SelectedDiscipline != null);
            ApplyFilterCommand = new RelayCommand(_ => ApplyFilter());
        }

        private void AddDiscipline()
        {
            if (!string.IsNullOrWhiteSpace(NewDisciplineName))
            {
                var discipline = new Discipline
                {
                    Name = NewDisciplineName,
                    IsPassed = NewDisciplineStatus == "True"
                };
                AllDisciplines.Add(discipline);
                ApplyFilter();

             
                NewDisciplineName = string.Empty;
                NewDisciplineStatus = "False";
            }
        }

        private void DeleteDiscipline()
        {
            if (SelectedDiscipline != null)
            {
                AllDisciplines.Remove(SelectedDiscipline);
                ApplyFilter();
            }
        }

        private void ChangeStatus()
        {
            if (SelectedDiscipline != null)
            {
                SelectedDiscipline.IsPassed = !SelectedDiscipline.IsPassed;
                ApplyFilter();
            }
        }

        private void ApplyFilter()
        {
            if (FilterPassed)
                FilteredDisciplines = new ObservableCollection<Discipline>(AllDisciplines.Where(d => d.IsPassed));
            else if (FilterNotPassed)
                FilteredDisciplines = new ObservableCollection<Discipline>(AllDisciplines.Where(d => !d.IsPassed));
            else
                FilteredDisciplines = new ObservableCollection<Discipline>(AllDisciplines);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}