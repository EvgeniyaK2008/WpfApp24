using System;
using System.ComponentModel;

namespace WpfApp24
{
    public class AttendanceRecord : INotifyPropertyChanged
    {
        public int EmployeeId { get; set; }

        private DateTime _date;
        private bool _isPresent;

        public DateTime Date
        {
            get => _date;
            set { _date = value; OnPropertyChanged(nameof(Date)); }
        }

        public bool IsPresent
        {
            get => _isPresent;
            set { _isPresent = value; OnPropertyChanged(nameof(IsPresent)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}