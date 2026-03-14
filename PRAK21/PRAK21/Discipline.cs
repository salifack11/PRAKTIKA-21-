using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PRAK21
{
    public class Discipline : INotifyPropertyChanged
    {
        private string name;
        private bool isPassed;

        public string Name
        {
            get => name;
            set { name = value; OnPropertyChanged(); }
        }

        public bool IsPassed
        {
            get => isPassed;
            set { isPassed = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}