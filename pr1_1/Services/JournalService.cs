using System.Collections.ObjectModel;
using System.Threading.Tasks;
using pr1_1.Models;

namespace pr1_1.Services
{
    public class JournalService
    {
        public async Task<ObservableCollection<StudentModel>> LoadStudentsAsync()
        {
            await Task.Delay(3000);

            return new ObservableCollection<StudentModel>()
            {
                new StudentModel()
                {
                    FullName = "Иванов Иван",
                    CourseName = "Математика",
                    Grade = 9,
                    Comment = "Отлично",
                    IsPresent = true
                },

                new StudentModel()
                {
                    FullName = "Петров Петр",
                    CourseName = "Информатика",
                    Grade = 7,
                    Comment = "Хорошо",
                    IsPresent = true
                }
            };
        }

        public void UpdateGrade(StudentModel student, int newGrade)
        {
            student.Grade = newGrade;
        }
    }
}