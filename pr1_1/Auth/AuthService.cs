using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using pr1_1.Models;

namespace pr1_1.Auth
{
    public class AuthService
    {
        private const string filePath =
            "users.json";

        public bool Login(
            string login,
            string password)
        {
            if (!File.Exists(filePath))
                return false;

            string json =
                File.ReadAllText(filePath);

            List<UserModel> users =
                JsonSerializer.Deserialize<
                    List<UserModel>>(json);

            return users.Any(u =>
                u.Login == login &&
                u.Password == password);
        }
    }
}