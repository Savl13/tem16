using ClosedXML.Excel;
using pr1_1.Models;
using System.Collections.ObjectModel;
using System.IO;

namespace pr1_1.Services
{
    public class ExcelService
    {
        public void ExportStudents(
            ObservableCollection<StudentModel> students)
        {
            // Создание Excel файла
            XLWorkbook workbook =
                new XLWorkbook();

            // Создание листа
            var worksheet =
                workbook.Worksheets.Add(
                    "Students");

            // Заголовки таблицы
            worksheet.Cell(1, 1).Value =
                "ФИО";

            worksheet.Cell(1, 2).Value =
                "Предмет";

            worksheet.Cell(1, 3).Value =
                "Оценка";

            worksheet.Cell(1, 4).Value =
                "Комментарий";

            worksheet.Cell(1, 5).Value =
                "Присутствовал";

            // Заполнение таблицы
            int row = 2;

            foreach (var student in students)
            {
                worksheet.Cell(row, 1).Value =
                    student.FullName;

                worksheet.Cell(row, 2).Value =
                    student.CourseName;

                worksheet.Cell(row, 3).Value =
                    student.Grade;

                worksheet.Cell(row, 4).Value =
                    student.Comment;

                worksheet.Cell(row, 5).Value =
                    student.IsPresent
                    ? "Да"
                    : "Нет";

                row++;
            }

            // Автоматическая ширина
            worksheet.Columns()
                     .AdjustToContents();

            // Путь сохранения
            string path =
                Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "Students.xlsx");

            // Сохранение файла
            workbook.SaveAs(path);
        }
    }
}