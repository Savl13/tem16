using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using pr1_1.Models;
using pr1_1.Services;
using System.Windows;

namespace pr1_1.ViewModels
{
    public class JournalViewModel : INotifyPropertyChanged
    {
        private readonly JournalService service;

        private readonly ExcelService excelService;

        public ObservableCollection<StudentModel> Students { get; set; }

        public ObservableCollection<CourseModel> Courses { get; set; }

        private StudentModel selectedStudent;

        public StudentModel SelectedStudent
        {
            get => selectedStudent;
            set
            {
                selectedStudent = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoadStudentsCommand { get; }

        public ICommand AddStudentCommand { get; }

        public ICommand DeleteStudentCommand { get; }

        public ICommand ExportExcelCommand { get; }

        private int progressValue;

        public int ProgressValue
        {
            get => progressValue;
            set
            {
                progressValue = value;
                OnPropertyChanged();
            }
        }

        private Visibility progressVisibility =
            Visibility.Collapsed;

        public Visibility ProgressVisibility
        {
            get => progressVisibility;
            set
            {
                progressVisibility = value;
                OnPropertyChanged();
            }
        }

        public JournalViewModel()
        {
            service = new JournalService();

            excelService =
                new ExcelService();


            Students = new ObservableCollection<StudentModel>();

            Courses = new ObservableCollection<CourseModel>()
            {
                new CourseModel() { Name = "Математика" },
                new CourseModel() { Name = "Информатика" },
                new CourseModel() { Name = "Физика" },
                new CourseModel() { Name = "Химия" }
            };

            LoadStudentsCommand =
                new RelayCommand(async obj =>
                    await LoadStudentsAsync());

            AddStudentCommand =
                new RelayCommand(AddStudent);

            DeleteStudentCommand =
                new RelayCommand(DeleteStudent);

            ExportExcelCommand =
                new RelayCommand(ExportExcel);
        }

        private async Task LoadStudentsAsync()
        {
            ProgressVisibility = Visibility.Visible;

            ProgressValue = 0;

            for (int i = 0; i <= 100; i += 20)
            {
                ProgressValue = i;
                await Task.Delay(500);
            }

            Students =
                await service.LoadStudentsAsync();

            OnPropertyChanged(nameof(Students));

            if (Students.Count > 0)
            {
                SelectedStudent = Students[0];
            }

            ProgressVisibility = Visibility.Collapsed;
        }

        private void AddStudent(object obj)
        {
            Students.Add(new StudentModel()
            {
                FullName = "Новый студент",
                CourseName = "Математика",
                Grade = 10,
                Comment = "Новая запись",
                IsPresent = true
            });
        }

        private void DeleteStudent(object obj)
        {
            if (SelectedStudent != null)
            {
                Students.Remove(SelectedStudent);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void ExportExcel(object obj)
        {
            excelService.ExportStudents(Students);

            MessageBox.Show(
                "Excel файл успешно создан!");
        }

        protected void OnPropertyChanged(
            [CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(prop));
        }
    }
}