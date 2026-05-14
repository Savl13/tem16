using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using pr1_1.Models;

namespace pr1_1.Services
{
    public class JsonService
    {
        private const string filePath = "journal.json";

        public ObservableCollection<StudentModel> LoadStudents()
        {
            if (!File.Exists(filePath))
            {
                return new ObservableCollection<StudentModel>();
            }

            string json =
                File.ReadAllText(filePath);

            return JsonSerializer.Deserialize<
                ObservableCollection<StudentModel>>(json);
        }

        public void SaveStudents(
            ObservableCollection<StudentModel> students)
        {
            string json =
                JsonSerializer.Serialize(
                    students,
                    new JsonSerializerOptions()
                    {
                        WriteIndented = true
                    });

            File.WriteAllText(filePath, json);
        }
    }
}