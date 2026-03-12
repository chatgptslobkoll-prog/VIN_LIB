using System;
using System.Data.SqlClient;

namespace TrafficPoliceAppWPF
{
    public class UserModel
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
    }

    public static class AuthService
    {
        private static readonly string connectionString = @"Server=PC33-8\SQLEXPRESS;Database=TrafficPoliceDB;Integrated Security=True;";
        private static UserModel currentUser;

        public static bool CheckLogin(string login, string password)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Проверяем пользователя с обычным паролем (без хеша)
                    string query = "SELECT Id, Login, FullName, Role FROM Users WHERE Login=@Login AND PasswordHash=@Password AND IsDeleted=0";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Login", login);
                    cmd.Parameters.AddWithValue("@Password", password); // Просто пароль, без хеша

                    var reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        currentUser = new UserModel
                        {
                            Id = reader.GetInt32(0),
                            Login = reader.GetString(1),
                            FullName = reader.GetString(2),
                            Role = reader.GetString(3)
                        };
                        return true;
                    }
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public static void Logout()
        {
            currentUser = null;
        }

        public static UserModel GetCurrentUser()
        {
            return currentUser;
        }
    }
}