// Models/LicenseModels.cs
using System;
using System.Collections.Generic;

namespace TrafficPoliceAppWPF.Models
{
    public class LicenseCategoryModel
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsSelected { get; set; } // Для UI
    }

    public class LicenseStatusModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ColorCode { get; set; }
    }

    public class DriverLicenseModel
    {
        public int Id { get; set; }
        public int DriverId { get; set; }
        public string DriverFullName { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string PassportSerial { get; set; }
        public string PassportNumber { get; set; }
        public string LicenseSeries { get; set; }
        public string LicenseNumber { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string IssuedBy { get; set; }
        public int CurrentStatusId { get; set; }
        public string CurrentStatusName { get; set; }
        public string StatusColorCode { get; set; }
        public string Description { get; set; }
        public string Categories { get; set; }
        public List<LicenseCategoryModel> CategoriesList { get; set; }
        public DateTime CreatedDate { get; set; }

        // Для отображения в DataGrid
        public string DisplayName => $"{LastName} {FirstName} {MiddleName}".Trim();
        public string LicenseFull => $"{LicenseSeries} {LicenseNumber}";
        public string IssueExpiry => $"{IssueDate:dd.MM.yyyy} - {ExpiryDate:dd.MM.yyyy}";
    }

    public class LicenseStatusHistoryModel
    {
        public int Id { get; set; }
        public int DriverLicenseId { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public string StatusColorCode { get; set; }
        public DateTime ChangeDate { get; set; }
        public string Comment { get; set; }
        public int ChangedByUserId { get; set; }
        public string ChangedByUserName { get; set; }
    }

    public class NewLicenseModel
    {
        public int? DriverId { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string PassportSerial { get; set; }
        public string PassportNumber { get; set; }
        public string LicenseSeries { get; set; }
        public string LicenseNumber { get; set; }
        public DateTime IssueDate { get; set; } = DateTime.Today;
        public DateTime ExpiryDate { get; set; } = DateTime.Today.AddYears(10);
        public string IssuedBy { get; set; }
        public List<int> SelectedCategoryIds { get; set; } = new List<int>();
        public string Description { get; set; }
    }

    // Для статистики
    public class MonthlyIssuedStats
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; }
        public int Count { get; set; }
    }

    public class SeizedLicenseStat
    {
        public string Period { get; set; } // Год, месяц или день недели
        public int Count { get; set; }
        public double Percentage { get; set; }
    }
}