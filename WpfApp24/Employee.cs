using System.ComponentModel;

namespace WpfApp24
{
    public class Employee : INotifyPropertyChanged
    {
        private static int _nextId = 1;

        public Employee()
        {
            Id = _nextId++;
        }

        public int Id { get; set; }

        private string _firstName;
        private string _lastName;
        private string _middleName;
        private string _position;
        private int _workHoursPerDay;
        private int _workDaysPerWeek;
        private string _department;
        private string _email;
        private string _phone;
        private string _notes;

        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(nameof(FirstName)); }
        }

        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(nameof(LastName)); }
        }

        public string MiddleName
        {
            get => _middleName;
            set { _middleName = value; OnPropertyChanged(nameof(MiddleName)); }
        }

        public string Position
        {
            get => _position;
            set { _position = value; OnPropertyChanged(nameof(Position)); }
        }

        public int WorkHoursPerDay
        {
            get => _workHoursPerDay;
            set { _workHoursPerDay = value; OnPropertyChanged(nameof(WorkHoursPerDay)); }
        }

        public int WorkDaysPerWeek
        {
            get => _workDaysPerWeek;
            set { _workDaysPerWeek = value; OnPropertyChanged(nameof(WorkDaysPerWeek)); }
        }

        public string Department
        {
            get => _department;
            set { _department = value; OnPropertyChanged(nameof(Department)); }
        }

        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(nameof(Email)); }
        }

        public string Phone
        {
            get => _phone;
            set { _phone = value; OnPropertyChanged(nameof(Phone)); }
        }

        public string Notes
        {
            get => _notes;
            set { _notes = value; OnPropertyChanged(nameof(Notes)); }
        }

        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}