using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace WpfApp24
{
    public class EmployeeService
    {
        private ObservableCollection<Employee> _employees;
        private ObservableCollection<AttendanceRecord> _attendanceRecords;
        private const string EmployeesFile = "employees.json";
        private const string AttendanceFile = "attendance.json";

        public EmployeeService()
        {
            _employees = LoadEmployees();
            _attendanceRecords = LoadAttendanceRecords();
        }

        public ObservableCollection<Employee> GetEmployees() => _employees;
        public ObservableCollection<AttendanceRecord> GetAttendanceRecords() => _attendanceRecords;

        public void AddEmployee(Employee employee)
        {
            _employees.Add(employee);
            SaveEmployees();
        }

        public void RemoveEmployee(int employeeId)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == employeeId);
            if (employee != null)
            {
                _employees.Remove(employee);

                var attendanceRecords = _attendanceRecords
                    .Where(r => r.EmployeeId == employeeId)
                    .ToList();

                foreach (var record in attendanceRecords)
                {
                    _attendanceRecords.Remove(record);
                }

                SaveEmployees();
                SaveAttendanceRecords();
            }
        }

        public void UpdateAttendance(AttendanceRecord record)
        {
            var existingRecord = _attendanceRecords.FirstOrDefault(r =>
                r.EmployeeId == record.EmployeeId && r.Date.Date == record.Date.Date);

            if (existingRecord != null)
            {
                existingRecord.IsPresent = record.IsPresent;
            }
            else
            {
                _attendanceRecords.Add(record);
            }

            SaveAttendanceRecords();
        }

        public bool? GetAttendanceStatus(int employeeId, DateTime date)
        {
            return _attendanceRecords.FirstOrDefault(r =>
                r.EmployeeId == employeeId && r.Date.Date == date.Date)?.IsPresent;
        }

        public int GetAttendanceCount(int employeeId, DateTime startDate, DateTime endDate)
        {
            return _attendanceRecords.Count(r =>
                r.EmployeeId == employeeId &&
                r.IsPresent &&
                r.Date >= startDate &&
                r.Date <= endDate);
        }

        public int GetTotalWorkDays(int employeeId, DateTime startDate, DateTime endDate)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == employeeId);
            if (employee == null) return 0;

            int totalDays = 0;
            var currentDate = startDate;

            while (currentDate <= endDate)
            {
                if (IsWorkDay(currentDate, employee.WorkDaysPerWeek))
                {
                    totalDays++;
                }
                currentDate = currentDate.AddDays(1);
            }

            return totalDays;
        }

        private bool IsWorkDay(DateTime date, int workDaysPerWeek)
        {
            return (int)date.DayOfWeek < workDaysPerWeek;
        }

        private ObservableCollection<Employee> LoadEmployees()
        {
            if (!File.Exists(EmployeesFile))
                return new ObservableCollection<Employee>();

            try
            {
                var json = File.ReadAllText(EmployeesFile);
                var list = JsonSerializer.Deserialize<List<Employee>>(json);
                return new ObservableCollection<Employee>(list ?? new List<Employee>());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading employees: {ex.Message}");
                return new ObservableCollection<Employee>();
            }
        }

        private void SaveEmployees()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(_employees.ToList(), options);
                File.WriteAllText(EmployeesFile, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving employees: {ex.Message}");
            }
        }

        private ObservableCollection<AttendanceRecord> LoadAttendanceRecords()
        {
            if (!File.Exists(AttendanceFile))
                return new ObservableCollection<AttendanceRecord>();

            try
            {
                var json = File.ReadAllText(AttendanceFile);
                var list = JsonSerializer.Deserialize<List<AttendanceRecord>>(json);
                return new ObservableCollection<AttendanceRecord>(list ?? new List<AttendanceRecord>());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading attendance: {ex.Message}");
                return new ObservableCollection<AttendanceRecord>();
            }
        }

        private void SaveAttendanceRecords()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(_attendanceRecords.ToList(), options);
                File.WriteAllText(AttendanceFile, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving attendance: {ex.Message}");
            }
        }
    }
}