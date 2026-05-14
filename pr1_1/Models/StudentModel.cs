using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace pr1_1.Models
{
    public class StudentModel : INotifyPropertyChanged
    {
        private string fullName;
        private string courseName;
        private int grade;
        private string comment;
        private bool isPresent;

        public string FullName
        {
            get => fullName;
            set
            {
                fullName = value;
                OnPropertyChanged();
            }
        }

        public string CourseName
        {
            get => courseName;
            set
            {
                courseName = value;
                OnPropertyChanged();
            }
        }

        public int Grade
        {
            get => grade;
            set
            {
                grade = value;
                OnPropertyChanged();
            }
        }

        public string Comment
        {
            get => comment;
            set
            {
                comment = value;
                OnPropertyChanged();
            }
        }

        public bool IsPresent
        {
            get => isPresent;
            set
            {
                isPresent = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(prop));
        }
    }
}