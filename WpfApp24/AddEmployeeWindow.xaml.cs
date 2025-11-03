using System.Windows;

namespace WpfApp24
{
    public partial class AddEmployeeWindow : Window
    {
        public Employee NewEmployee { get; private set; }

        public AddEmployeeWindow()
        {
            InitializeComponent();
            NewEmployee = new Employee();

            Loaded += (s, e) => LastNameTextBox.Focus();
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
           
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                MessageBox.Show("Please fill required fields: First Name and Last Name",
                              "Required Fields",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                return;
            }

           
            if (!int.TryParse(HoursTextBox.Text, out int hours) || hours <= 0)
            {
                MessageBox.Show("Please enter valid work hours (positive number)",
                              "Invalid Input",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                HoursTextBox.Focus();
                return;
            }

            if (!int.TryParse(DaysTextBox.Text, out int days) || days <= 0 || days > 7)
            {
                MessageBox.Show("Please enter valid work days (1-7)",
                              "Invalid Input",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                DaysTextBox.Focus();
                return;
            }

           
            NewEmployee.FirstName = FirstNameTextBox.Text.Trim();
            NewEmployee.LastName = LastNameTextBox.Text.Trim();
            NewEmployee.MiddleName = MiddleNameTextBox.Text.Trim();
            NewEmployee.Position = PositionTextBox.Text.Trim();
            NewEmployee.WorkHoursPerDay = hours;
            NewEmployee.WorkDaysPerWeek = days;

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}