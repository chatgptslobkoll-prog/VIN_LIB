using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using TrafficPoliceAppWPF.Models;

namespace TrafficPoliceAppWPF
{
    public class DriverModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string PassportSerial { get; set; }
        public string PassportNumber { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string CompanyName { get; set; }
        public string JobTitleName { get; set; }
    }

    public class RegionModel
    {
        public int Id { get; set; }
        public string RegionNameRU { get; set; }
        public string AllCodes { get; set; }
        public string ISO31662 { get; set; }
    }

    public class CompanyModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class JobTitleModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class FineModel
    {
        public int Id { get; set; }
        public string FineId { get; set; }
        public string CarNumber { get; set; }
        public string Region { get; set; }
        public DateTime CreateDate { get; set; }
    }

    public static class DatabaseHelper
    {
        private static readonly string connectionString = @"Server=PC33-8\SQLEXPRESS;Database=TrafficPoliceDB;Integrated Security=True;";

        public static List<DriverModel> GetAllDrivers()
        {
            var list = new List<DriverModel>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT Id, FirstName, LastName, MiddleName, 
                               PassportSerial, PassportNumber, Phone, Email, Address,
                               CompanyName, JobTitleName 
                        FROM vDriversFull";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new DriverModel
                        {
                            Id = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                            MiddleName = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            PassportSerial = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            PassportNumber = reader.IsDBNull(5) ? "" : reader.GetString(5),
                            Phone = reader.IsDBNull(6) ? "" : reader.GetString(6),
                            Email = reader.IsDBNull(7) ? "" : reader.GetString(7),
                            Address = reader.IsDBNull(8) ? "" : reader.GetString(8),
                            CompanyName = reader.IsDBNull(9) ? "" : reader.GetString(9),
                            JobTitleName = reader.IsDBNull(10) ? "" : reader.GetString(10)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки водителей: {ex.Message}");
            }
            return list;
        }

        public static List<RegionModel> GetAllRegions()
        {
            var list = new List<RegionModel>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Id, RegionNameRU, AllCodes, ISO31662 FROM vRegionsFull";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new RegionModel
                        {
                            Id = reader.GetInt32(0),
                            RegionNameRU = reader.GetString(1),
                            AllCodes = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            ISO31662 = reader.IsDBNull(3) ? "" : reader.GetString(3)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки регионов: {ex.Message}");
            }
            return list;
        }

        public static List<CompanyModel> GetAllCompanies()
        {
            var list = new List<CompanyModel>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT Id, Name FROM Companies ORDER BY Name", conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new CompanyModel
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки компаний: {ex.Message}");
            }
            return list;
        }

        public static List<JobTitleModel> GetAllJobTitles()
        {
            var list = new List<JobTitleModel>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT Id, Name FROM JobTitles ORDER BY Name", conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new JobTitleModel
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки должностей: {ex.Message}");
            }
            return list;

        }
        public static List<FineModel> GetAllFines()
        {
            var list = new List<FineModel>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Id, FineId, CarNumber, Region, CreateDate FROM Fines";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new FineModel
                        {
                            Id = reader.GetInt32(0),
                            FineId = reader.GetString(1),
                            CarNumber = reader.GetString(2),
                            Region = reader.GetString(3),
                            CreateDate = reader.GetDateTime(4)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки штрафов: {ex.Message}");
            }
            return list;
        }
        // Добавьте в класс DatabaseHelper

        // Получение всех категорий прав
        public static List<LicenseCategoryModel> GetAllLicenseCategories()
        {
            var list = new List<LicenseCategoryModel>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Id, Code, Name, Description FROM LicenseCategories WHERE IsDeleted = 0 ORDER BY Code";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new LicenseCategoryModel
                        {
                            Id = reader.GetInt32(0),
                            Code = reader.GetString(1),
                            Name = reader.GetString(2),
                            Description = reader.IsDBNull(3) ? "" : reader.GetString(3)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}");
            }
            return list;
        }

        // Получение всех статусов
        public static List<LicenseStatusModel> GetAllLicenseStatuses()
        {
            var list = new List<LicenseStatusModel>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Id, Name, ColorCode FROM LicenseStatuses WHERE IsDeleted = 0";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new LicenseStatusModel
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            ColorCode = reader.GetString(2)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки статусов: {ex.Message}");
            }
            return list;
        }

        // В классе DatabaseHelper исправьте метод GetAllDriverLicenses
        public static List<DriverLicenseModel> GetAllDriverLicenses()
        {
            var list = new List<DriverLicenseModel>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT Id, DriverId, DriverFullName, LastName, FirstName, MiddleName, 
                       PassportSerial, PassportNumber, LicenseSeries, LicenseNumber, 
                       IssueDate, ExpiryDate, IssuedBy, CurrentStatusId, CurrentStatusName, 
                       StatusColorCode, Description, Categories, CreatedDate 
                FROM vDriverLicensesFull 
                ORDER BY CreatedDate DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        var license = new DriverLicenseModel
                        {
                            Id = reader.GetInt32(0),
                            DriverId = reader.GetInt32(1),
                            DriverFullName = reader.GetString(2),
                            LastName = reader.GetString(3),
                            FirstName = reader.GetString(4),
                            MiddleName = reader.IsDBNull(5) ? "" : reader.GetString(5),
                            PassportSerial = reader.IsDBNull(6) ? "" : reader.GetString(6),
                            PassportNumber = reader.IsDBNull(7) ? "" : reader.GetString(7),
                            LicenseSeries = reader.IsDBNull(8) ? "" : reader.GetString(8),
                            LicenseNumber = reader.GetString(9),
                            IssueDate = reader.GetDateTime(10),
                            ExpiryDate = reader.GetDateTime(11),
                            IssuedBy = reader.IsDBNull(12) ? "" : reader.GetString(12),
                            CurrentStatusId = reader.GetInt32(13),
                            CurrentStatusName = reader.GetString(14),
                            StatusColorCode = reader.GetString(15),
                            Description = reader.IsDBNull(16) ? "" : reader.GetString(16),
                            Categories = reader.IsDBNull(17) ? "" : reader.GetString(17),
                            CreatedDate = reader.GetDateTime(18)
                        };
                        list.Add(license);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки ВУ: {ex.Message}");
                // Возвращаем пустой список, а не null
            }
            return list; // Всегда возвращаем список (может быть пустым)
        }

        // Получение ВУ по ID водителя
        public static List<DriverLicenseModel> GetLicensesByDriverId(int driverId)
        {
            var list = new List<DriverLicenseModel>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Id, DriverId, DriverFullName, LastName, FirstName, MiddleName, " +
                                  "PassportSerial, PassportNumber, LicenseSeries, LicenseNumber, " +
                                  "IssueDate, ExpiryDate, IssuedBy, CurrentStatusId, CurrentStatusName, " +
                                  "StatusColorCode, Description, Categories, CreatedDate " +
                                  "FROM vDriverLicensesFull WHERE DriverId = @DriverId ORDER BY IssueDate DESC";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DriverId", driverId);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new DriverLicenseModel
                        {
                            Id = reader.GetInt32(0),
                            DriverId = reader.GetInt32(1),
                            DriverFullName = reader.GetString(2),
                            LastName = reader.GetString(3),
                            FirstName = reader.GetString(4),
                            MiddleName = reader.IsDBNull(5) ? "" : reader.GetString(5),
                            PassportSerial = reader.IsDBNull(6) ? "" : reader.GetString(6),
                            PassportNumber = reader.IsDBNull(7) ? "" : reader.GetString(7),
                            LicenseSeries = reader.IsDBNull(8) ? "" : reader.GetString(8),
                            LicenseNumber = reader.GetString(9),
                            IssueDate = reader.GetDateTime(10),
                            ExpiryDate = reader.GetDateTime(11),
                            IssuedBy = reader.IsDBNull(12) ? "" : reader.GetString(12),
                            CurrentStatusId = reader.GetInt32(13),
                            CurrentStatusName = reader.GetString(14),
                            StatusColorCode = reader.GetString(15),
                            Description = reader.IsDBNull(16) ? "" : reader.GetString(16),
                            Categories = reader.IsDBNull(17) ? "" : reader.GetString(17),
                            CreatedDate = reader.GetDateTime(18)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки ВУ водителя: {ex.Message}");
            }
            return list;
        }

        // Получение истории статусов ВУ
        public static List<LicenseStatusHistoryModel> GetLicenseStatusHistory(int licenseId)
        {
            var list = new List<LicenseStatusHistoryModel>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT h.Id, h.DriverLicenseId, h.StatusId, s.Name, s.ColorCode,
                       h.ChangeDate, h.Comment, h.ChangedByUserId, u.FullName
                FROM LicenseStatusHistory h
                JOIN LicenseStatuses s ON h.StatusId = s.Id
                JOIN Users u ON h.ChangedByUserId = u.Id
                WHERE h.DriverLicenseId = @LicenseId AND h.IsDeleted = 0
                ORDER BY h.ChangeDate DESC";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@LicenseId", licenseId);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new LicenseStatusHistoryModel
                        {
                            Id = reader.GetInt32(0),
                            DriverLicenseId = reader.GetInt32(1),
                            StatusId = reader.GetInt32(2),
                            StatusName = reader.GetString(3),
                            StatusColorCode = reader.GetString(4),
                            ChangeDate = reader.GetDateTime(5),
                            Comment = reader.IsDBNull(6) ? "" : reader.GetString(6),
                            ChangedByUserId = reader.GetInt32(7),
                            ChangedByUserName = reader.GetString(8)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки истории статусов: {ex.Message}");
            }
            return list;
        }

        // Добавление нового ВУ
        public static int AddDriverLicense(NewLicenseModel license, int currentUserId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // Если новый водитель, сначала добавляем его
                        if (license.DriverId == null || license.DriverId == 0)
                        {
                            // Получаем максимальный ID
                            SqlCommand cmdMaxId = new SqlCommand("SELECT ISNULL(MAX(Id), 0) + 1 FROM Drivers", conn, transaction);
                            int newDriverId = (int)cmdMaxId.ExecuteScalar();

                            SqlCommand cmdDriver = new SqlCommand(@"
                        INSERT INTO Drivers (Id, FirstName, LastName, MiddleName, PassportSerial, PassportNumber, CreatedDate)
                        VALUES (@Id, @FirstName, @LastName, @MiddleName, @PassportSerial, @PassportNumber, GETDATE())", conn, transaction);

                            cmdDriver.Parameters.AddWithValue("@Id", newDriverId);
                            cmdDriver.Parameters.AddWithValue("@FirstName", license.FirstName);
                            cmdDriver.Parameters.AddWithValue("@LastName", license.LastName);
                            cmdDriver.Parameters.AddWithValue("@MiddleName", (object)license.MiddleName ?? DBNull.Value);
                            cmdDriver.Parameters.AddWithValue("@PassportSerial", (object)license.PassportSerial ?? DBNull.Value);
                            cmdDriver.Parameters.AddWithValue("@PassportNumber", (object)license.PassportNumber ?? DBNull.Value);

                            cmdDriver.ExecuteNonQuery();
                            license.DriverId = newDriverId;
                        }

                        // Добавляем ВУ
                        SqlCommand cmdLicense = new SqlCommand(@"
                    INSERT INTO DriverLicenses (DriverId, LicenseSeries, LicenseNumber, IssueDate, ExpiryDate, 
                                                IssuedBy, CurrentStatusId, Description, CreatedDate)
                    VALUES (@DriverId, @LicenseSeries, @LicenseNumber, @IssueDate, @ExpiryDate, 
                            @IssuedBy, 1, @Description, GETDATE());
                    SELECT SCOPE_IDENTITY();", conn, transaction);

                        cmdLicense.Parameters.AddWithValue("@DriverId", license.DriverId);
                        cmdLicense.Parameters.AddWithValue("@LicenseSeries", (object)license.LicenseSeries ?? DBNull.Value);
                        cmdLicense.Parameters.AddWithValue("@LicenseNumber", license.LicenseNumber);
                        cmdLicense.Parameters.AddWithValue("@IssueDate", license.IssueDate);
                        cmdLicense.Parameters.AddWithValue("@ExpiryDate", license.ExpiryDate);
                        cmdLicense.Parameters.AddWithValue("@IssuedBy", (object)license.IssuedBy ?? DBNull.Value);
                        cmdLicense.Parameters.AddWithValue("@Description", (object)license.Description ?? DBNull.Value);

                        int licenseId = Convert.ToInt32(cmdLicense.ExecuteScalar());

                        // Добавляем категории
                        foreach (int categoryId in license.SelectedCategoryIds)
                        {
                            SqlCommand cmdCategory = new SqlCommand(@"
                        INSERT INTO DriverLicenseCategories (DriverLicenseId, CategoryId)
                        VALUES (@LicenseId, @CategoryId)", conn, transaction);

                            cmdCategory.Parameters.AddWithValue("@LicenseId", licenseId);
                            cmdCategory.Parameters.AddWithValue("@CategoryId", categoryId);
                            cmdCategory.ExecuteNonQuery();
                        }

                        // Добавляем запись в историю (начальный статус)
                        SqlCommand cmdHistory = new SqlCommand(@"
                    INSERT INTO LicenseStatusHistory (DriverLicenseId, StatusId, ChangeDate, Comment, ChangedByUserId)
                    VALUES (@LicenseId, 1, GETDATE(), @Comment, @UserId)", conn, transaction);

                        cmdHistory.Parameters.AddWithValue("@LicenseId", licenseId);
                        cmdHistory.Parameters.AddWithValue("@Comment", "Первоначальная выдача");
                        cmdHistory.Parameters.AddWithValue("@UserId", currentUserId);
                        cmdHistory.ExecuteNonQuery();

                        transaction.Commit();
                        return licenseId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка добавления ВУ: {ex.Message}");
                return 0;
            }
        }

        // Изменение статуса ВУ
        public static bool ChangeLicenseStatus(int licenseId, int newStatusId, string comment, int userId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // Обновляем текущий статус
                        SqlCommand cmdUpdate = new SqlCommand(@"
                    UPDATE DriverLicenses SET CurrentStatusId = @StatusId
                    WHERE Id = @LicenseId", conn, transaction);

                        cmdUpdate.Parameters.AddWithValue("@StatusId", newStatusId);
                        cmdUpdate.Parameters.AddWithValue("@LicenseId", licenseId);
                        cmdUpdate.ExecuteNonQuery();

                        // Добавляем запись в историю
                        SqlCommand cmdHistory = new SqlCommand(@"
                    INSERT INTO LicenseStatusHistory (DriverLicenseId, StatusId, ChangeDate, Comment, ChangedByUserId)
                    VALUES (@LicenseId, @StatusId, GETDATE(), @Comment, @UserId)", conn, transaction);

                        cmdHistory.Parameters.AddWithValue("@LicenseId", licenseId);
                        cmdHistory.Parameters.AddWithValue("@StatusId", newStatusId);
                        cmdHistory.Parameters.AddWithValue("@Comment", (object)comment ?? DBNull.Value);
                        cmdHistory.Parameters.AddWithValue("@UserId", userId);
                        cmdHistory.ExecuteNonQuery();

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка изменения статуса: {ex.Message}");
                return false;
            }
        }

        // Загрузка данных из Excel
        public static bool LoadDriversFromExcel(string filePath)
        {
            // Здесь должна быть логика загрузки из Excel
            // В реальном проекте используйте библиотеку типа EPPlus или NPOI
            System.Windows.MessageBox.Show("Загрузка из Excel будет реализована позже");
            return true;
        }

        // Статистика выданных ВУ по месяцам
        public static List<MonthlyIssuedStats> GetMonthlyIssuedStats(int year)
        {
            var list = new List<MonthlyIssuedStats>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT YEAR(IssueDate) as Year, MONTH(IssueDate) as Month, 
                       DATENAME(month, IssueDate) as MonthName, COUNT(*) as Count
                FROM DriverLicenses
                WHERE YEAR(IssueDate) = @Year AND IsDeleted = 0
                GROUP BY YEAR(IssueDate), MONTH(IssueDate), DATENAME(month, IssueDate)
                ORDER BY Month";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Year", year);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        list.Add(new MonthlyIssuedStats
                        {
                            Year = reader.GetInt32(0),
                            Month = reader.GetInt32(1),
                            MonthName = reader.GetString(2),
                            Count = reader.GetInt32(3)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка получения статистики: {ex.Message}");
            }
            return list;
        }

        // Статистика изъятых ВУ по годам
        public static List<SeizedLicenseStat> GetSeizedByYears(int startYear, int endYear)
        {
            var list = new List<SeizedLicenseStat>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT YEAR(h.ChangeDate) as Year, COUNT(*) as Count
                FROM LicenseStatusHistory h
                JOIN DriverLicenses dl ON h.DriverLicenseId = dl.Id
                WHERE h.StatusId = 4 -- Изъят
                    AND YEAR(h.ChangeDate) BETWEEN @StartYear AND @EndYear
                    AND dl.IsDeleted = 0
                GROUP BY YEAR(h.ChangeDate)
                ORDER BY Year";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@StartYear", startYear);
                    cmd.Parameters.AddWithValue("@EndYear", endYear);
                    SqlDataReader reader = cmd.ExecuteReader();

                    int total = 0;
                    var tempList = new List<SeizedLicenseStat>();

                    while (reader.Read())
                    {
                        var stat = new SeizedLicenseStat
                        {
                            Period = reader.GetInt32(0).ToString(),
                            Count = reader.GetInt32(1)
                        };
                        tempList.Add(stat);
                        total += stat.Count;
                    }

                    // Рассчитываем проценты
                    foreach (var stat in tempList)
                    {
                        stat.Percentage = total > 0 ? Math.Round((double)stat.Count / total * 100, 2) : 0;
                        list.Add(stat);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка получения статистики: {ex.Message}");
            }
            return list;
        }

        // Статистика изъятых ВУ по месяцам
        public static List<SeizedLicenseStat> GetSeizedByMonths(int year)
        {
            var list = new List<SeizedLicenseStat>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT MONTH(h.ChangeDate) as Month, DATENAME(month, h.ChangeDate) as MonthName, COUNT(*) as Count
                FROM LicenseStatusHistory h
                JOIN DriverLicenses dl ON h.DriverLicenseId = dl.Id
                WHERE h.StatusId = 4 -- Изъят
                    AND YEAR(h.ChangeDate) = @Year
                    AND dl.IsDeleted = 0
                GROUP BY MONTH(h.ChangeDate), DATENAME(month, h.ChangeDate)
                ORDER BY Month";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Year", year);
                    SqlDataReader reader = cmd.ExecuteReader();

                    int total = 0;
                    var tempList = new List<SeizedLicenseStat>();

                    while (reader.Read())
                    {
                        var stat = new SeizedLicenseStat
                        {
                            Period = reader.GetString(1),
                            Count = reader.GetInt32(2)
                        };
                        tempList.Add(stat);
                        total += stat.Count;
                    }

                    foreach (var stat in tempList)
                    {
                        stat.Percentage = total > 0 ? Math.Round((double)stat.Count / total * 100, 2) : 0;
                        list.Add(stat);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка получения статистики: {ex.Message}");
            }
            return list;
        }

        // Статистика изъятых ВУ по дням недели
        public static List<SeizedLicenseStat> GetSeizedByWeekDays(int year, int month)
        {
            var list = new List<SeizedLicenseStat>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT DATEPART(weekday, h.ChangeDate) as WeekDayNum,
                       DATENAME(weekday, h.ChangeDate) as WeekDayName,
                       COUNT(*) as Count
                FROM LicenseStatusHistory h
                JOIN DriverLicenses dl ON h.DriverLicenseId = dl.Id
                WHERE h.StatusId = 4 -- Изъят
                    AND YEAR(h.ChangeDate) = @Year
                    AND MONTH(h.ChangeDate) = @Month
                    AND dl.IsDeleted = 0
                GROUP BY DATEPART(weekday, h.ChangeDate), DATENAME(weekday, h.ChangeDate)
                ORDER BY WeekDayNum";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Year", year);
                    cmd.Parameters.AddWithValue("@Month", month);
                    SqlDataReader reader = cmd.ExecuteReader();

                    int total = 0;
                    var tempList = new List<SeizedLicenseStat>();

                    while (reader.Read())
                    {
                        var stat = new SeizedLicenseStat
                        {
                            Period = reader.GetString(1),
                            Count = reader.GetInt32(2)
                        };
                        tempList.Add(stat);
                        total += stat.Count;
                    }

                    foreach (var stat in tempList)
                    {
                        stat.Percentage = total > 0 ? Math.Round((double)stat.Count / total * 100, 2) : 0;
                        list.Add(stat);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка получения статистики: {ex.Message}");
            }
            return list;
        }

        // Экспорт в CSV
        public static void ExportToCSV(List<SeizedLicenseStat> data, string filePath, string title)
        {
            try
            {
                using (var writer = new System.IO.StreamWriter(filePath, false, System.Text.Encoding.UTF8))
                {
                    writer.WriteLine(title);
                    writer.WriteLine("Период;Количество;Процент");
                    foreach (var item in data)
                    {
                        writer.WriteLine($"{item.Period};{item.Count};{item.Percentage}%");
                    }
                }
                System.Windows.MessageBox.Show($"Данные экспортированы в {filePath}");
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка экспорта: {ex.Message}");
            }
        }
        // Добавьте этот метод в класс DatabaseHelper
        public static List<dynamic> ExecuteQuery(string query, Dictionary<string, object> parameters = null)
        {
            var list = new List<dynamic>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);

                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        var obj = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            obj[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                        }
                        list.Add(obj);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка выполнения запроса: {ex.Message}");
            }
            return list;
        }
    }
}