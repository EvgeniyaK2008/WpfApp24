using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WpfApp24
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private EmployeeService _employeeService;
        private ObservableCollection<Employee> _employees;

        public ObservableCollection<Employee> Employees
        {
            get => _employees;
            set
            {
                _employees = value;
                OnPropertyChanged();
            }
        }

        public MainViewModel()
        {
            _employeeService = new EmployeeService();
            Employees = _employeeService.GetEmployees();
        }

        public void AddEmployee(Employee employee)
        {
            _employeeService.AddEmployee(employee);
            Employees = _employeeService.GetEmployees();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}