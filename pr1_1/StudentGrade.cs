using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace pr1_1
{
    public class StudentGrade : INotifyPropertyChanged
    {
        private string fullName;
        private string subject;
        private int grade;
        private string comment;
        private bool isPresent;

        public string FullName
        {
            get => fullName;
            set { fullName = value; OnPropertyChanged(); }
        }

        public string Subject
        {
            get => subject;
            set { subject = value; OnPropertyChanged(); }
        }

        public int Grade
        {
            get => grade;
            set { grade = value; OnPropertyChanged(); }
        }

        public string Comment
        {
            get => comment;
            set { comment = value; OnPropertyChanged(); }
        }

        public bool IsPresent
        {
            get => isPresent;
            set { isPresent = value; OnPropertyChanged(); }
        }

        public double AverageGrade => Grade;

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}