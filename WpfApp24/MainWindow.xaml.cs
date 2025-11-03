using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp24
{
    public partial class MainWindow : Window
    {
        private EmployeeService _employeeService;
        private DateTime _currentDate;
        private Employee _selectedEmployee;

        public MainWindow()
        {
            InitializeComponent();
            _employeeService = new EmployeeService();
            _currentDate = DateTime.Now;

            InitializeDateControls();
            GenerateAttendanceTable();
            UpdateStatistics();
        }

        private void InitializeDateControls()
        {
            for (int i = 1; i <= 12; i++)
            {
                var date = new DateTime(2024, i, 1);
                MonthComboBox.Items.Add(new ComboBoxItem
                {
                    Content = date.ToString("MMMM"),
                    Tag = i
                });
            }

            MonthComboBox.SelectedIndex = _currentDate.Month - 1;

            for (int year = 2020; year <= 2030; year++)
            {
                YearComboBox.Items.Add(year);
            }

            YearComboBox.SelectedItem = _currentDate.Year;
        }

        private void GenerateAttendanceTable()
        {
            AttendanceGrid.Children.Clear();
            AttendanceGrid.ColumnDefinitions.Clear();
            AttendanceGrid.RowDefinitions.Clear();

            var employees = _employeeService.GetEmployees();
            if (employees.Count == 0) return;

            var daysInMonth = DateTime.DaysInMonth(_currentDate.Year, _currentDate.Month);

           
            AttendanceGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(40) });

            for (int i = 0; i < employees.Count; i++)
            {
                AttendanceGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(45) });
            }


            AttendanceGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(50) }); // Delete button
            AttendanceGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(200) }); // Names
            for (int day = 1; day <= daysInMonth; day++)
            {
                AttendanceGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(40) }); // Days
            }

            var nameHeader = new TextBlock
            {
                Text = "Employee",
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(0x44, 0x2D, 0x25)),
                Margin = new Thickness(10),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Left
            };
            Grid.SetRow(nameHeader, 0);
            Grid.SetColumn(nameHeader, 1);
            AttendanceGrid.Children.Add(nameHeader);

            for (int day = 1; day <= daysInMonth; day++)
            {
                var dayHeader = new TextBlock
                {
                    Text = day.ToString(),
                    FontSize = 12,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(Color.FromRgb(0x44, 0x2D, 0x25)),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(2)
                };
                Grid.SetRow(dayHeader, 0);
                Grid.SetColumn(dayHeader, day + 1);
                AttendanceGrid.Children.Add(dayHeader);
            }

            for (int empIndex = 0; empIndex < employees.Count; empIndex++)
            {
                var employee = employees[empIndex];
                int row = empIndex + 1;

                var deleteButton = new Button
                {
                    Content = "×",
                    Width = 35,
                    Height = 35,
                    FontSize = 16,
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(5),
                    Background = new SolidColorBrush(Color.FromRgb(0xF4, 0x43, 0x36)),
                    Foreground = Brushes.White,
                    Tag = employee.Id
                };
                deleteButton.Click += DeleteButton_Click;
                Grid.SetRow(deleteButton, row);
                Grid.SetColumn(deleteButton, 0);
                AttendanceGrid.Children.Add(deleteButton);

                var nameText = new TextBlock
                {
                    Text = employee.FullName,
                    FontSize = 13,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = new SolidColorBrush(Color.FromRgb(0x44, 0x2D, 0x25)),
                    Margin = new Thickness(10, 5, 5, 5),
                    VerticalAlignment = VerticalAlignment.Center,
                    ToolTip = $"Position: {employee.Position}\nHours: {employee.WorkHoursPerDay}/day\nDays per week: {employee.WorkDaysPerWeek}"
                };
                nameText.MouseLeftButtonDown += (s, e) => SelectEmployee(employee);

                if (_selectedEmployee != null && _selectedEmployee.Id == employee.Id)
                {
                    nameText.Background = new SolidColorBrush(Color.FromRgb(0xBB, 0xDE, 0xFB));
                    nameText.FontWeight = FontWeights.Bold;
                }
                else
                {
                    nameText.Background = Brushes.Transparent;
                }

                Grid.SetRow(nameText, row);
                Grid.SetColumn(nameText, 1);
                AttendanceGrid.Children.Add(nameText);

                for (int day = 1; day <= daysInMonth; day++)
                {
                    var date = new DateTime(_currentDate.Year, _currentDate.Month, day);
                    var checkBox = new CheckBox
                    {
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        Width = 25,
                        Height = 25,
                        Tag = new { EmployeeId = employee.Id, Date = date }
                    };

                    var currentStatus = _employeeService.GetAttendanceStatus(employee.Id, date);
                    if (currentStatus.HasValue)
                    {
                        checkBox.IsChecked = currentStatus.Value;
                    }

                    checkBox.Checked += AttendanceCheckBox_Changed;
                    checkBox.Unchecked += AttendanceCheckBox_Changed;

                    Grid.SetRow(checkBox, row);
                    Grid.SetColumn(checkBox, day + 1);
                    AttendanceGrid.Children.Add(checkBox);
                }
            }
        }

        private void SelectEmployee(Employee employee)
        {
            _selectedEmployee = employee;
            GenerateAttendanceTable();
            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            if (_selectedEmployee == null)
            {
                StatisticsTextBlock.Text = "Select an employee to view statistics";
                return;
            }

            var startDate = new DateTime(_currentDate.Year, _currentDate.Month, 1);
            var endDate = new DateTime(_currentDate.Year, _currentDate.Month,
                DateTime.DaysInMonth(_currentDate.Year, _currentDate.Month));

            var attendanceCount = _employeeService.GetAttendanceCount(_selectedEmployee.Id, startDate, endDate);
            var totalWorkDays = _employeeService.GetTotalWorkDays(_selectedEmployee.Id, startDate, endDate);
            var absenceCount = totalWorkDays - attendanceCount;
            var attendancePercentage = totalWorkDays > 0 ? (attendanceCount * 100.0 / totalWorkDays) : 0;

            StatisticsTextBlock.Text = $"{_selectedEmployee.FullName} - " +
                                     $"Present: {attendanceCount}/{totalWorkDays} days " +
                                     $"({attendancePercentage:F1}%) " +
                                     $"Absent: {absenceCount} days";
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            int employeeId = (int)button.Tag;

            var employee = _employeeService.GetEmployees().FirstOrDefault(e => e.Id == employeeId);
            if (employee != null)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete {employee.FullName}?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    _employeeService.RemoveEmployee(employeeId);
                    if (_selectedEmployee != null && _selectedEmployee.Id == employeeId)
                    {
                        _selectedEmployee = null;
                    }
                    GenerateAttendanceTable();
                    UpdateStatistics();
                }
            }
        }

        private void DeleteEmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedEmployee == null)
            {
                MessageBox.Show("Please select an employee first");
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete {_selectedEmployee.FullName}?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _employeeService.RemoveEmployee(_selectedEmployee.Id);
                _selectedEmployee = null;
                GenerateAttendanceTable();
                UpdateStatistics();
            }
        }

        private void ShowStatisticsButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedEmployee == null)
            {
                MessageBox.Show("Please select an employee first by clicking on their name");
                return;
            }
            UpdateStatistics();
        }

        private void AttendanceCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            var checkBox = (CheckBox)sender;
            dynamic tag = checkBox.Tag;

            var record = new AttendanceRecord
            {
                EmployeeId = tag.EmployeeId,
                Date = tag.Date,
                IsPresent = checkBox.IsChecked == true
            };

            _employeeService.UpdateAttendance(record);

            if (_selectedEmployee != null && _selectedEmployee.Id == tag.EmployeeId)
            {
                UpdateStatistics();
            }
        }

        private void AddEmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEmployeeWindow();
            if (addWindow.ShowDialog() == true)
            {
                _employeeService.AddEmployee(addWindow.NewEmployee);
                GenerateAttendanceTable();
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            GenerateAttendanceTable();
            UpdateStatistics();
        }

        private void MonthComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MonthComboBox.SelectedItem is ComboBoxItem selectedMonth)
            {
                _currentDate = new DateTime(_currentDate.Year, (int)selectedMonth.Tag, 1);
                GenerateAttendanceTable();
                UpdateStatistics();
            }
        }

        private void YearComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (YearComboBox.SelectedItem is int selectedYear)
            {
                _currentDate = new DateTime(selectedYear, _currentDate.Month, 1);
                GenerateAttendanceTable();
                UpdateStatistics();
            }
        }
    }
}