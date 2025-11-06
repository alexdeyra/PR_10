
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace PR8.Models
{
    public class NewPatient : INotifyPropertyChanged
    {
        private string id_;
        public string Id
        {
            get => id_;
            set
            {
                if (id_ != value)
                {
                    id_ = value;
                    OnPropertyChanged();
                }
            }
        }

        private string name_ = "Введите имя";
        public string Name
        {
            get => name_;
            set
            {
                if (name_ != value)
                {
                    name_ = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FullName));
                }
            }
        }

        private string lastname_ = "Введите фамилию";
        public string LastName
        {
            get => lastname_;
            set
            {
                if (lastname_ != value)
                {
                    lastname_ = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FullName));
                }
            }
        }

        private string middlename_ = "Введите отчество";
        public string MiddleName
        {
            get => middlename_;
            set
            {
                if (middlename_ != value)
                {
                    middlename_ = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FullName));
                }
            }
        }

        private DateTime birthday_ = DateTime.Now;
        public DateTime Birthday
        {
            get => birthday_;
            set
            {
                if (birthday_ != value)
                {
                    birthday_ = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Age));
                    OnPropertyChanged(nameof(IsAdult));
                    OnPropertyChanged(nameof(AgeDisplay));
                }
            }
        }

        private string phoneNumber_ = "Введите телефон";
        public string PhoneNumber
        {
            get => phoneNumber_;
            set
            {
                if (phoneNumber_ != value)
                {
                    phoneNumber_ = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FormattedPhoneNumber));
                }
            }
        }

        private ObservableCollection<Appointment> appointmentStories_ = new ObservableCollection<Appointment>();
        public ObservableCollection<Appointment> AppointmentStories
        {
            get => appointmentStories_;
            set
            {
                if (appointmentStories_ != value)
                {
                    appointmentStories_ = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(LastAppointmentDate));
                    OnPropertyChanged(nameof(DaysSinceLastAppointment));
                    OnPropertyChanged(nameof(DaysSinceLastAppointmentDisplay));
                }
            }
        }

        // Вычисляемые свойства
        public string FullName => $"{LastName} {Name} {MiddleName}";

        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - Birthday.Year;
                if (Birthday.Date > today.AddYears(-age)) age--;
                return age;
            }
        }

        public bool IsAdult => Age >= 18;

        public string AgeDisplay => $"{Age} лет ({(IsAdult ? "совершеннолетний" : "несовершеннолетний")})";

        public string FormattedPhoneNumber
        {
            get
            {
                if (string.IsNullOrWhiteSpace(PhoneNumber) || PhoneNumber == "Введите телефон")
                    return "Не указан";

                var digits = new string(PhoneNumber.Where(char.IsDigit).ToArray());

                if (digits.Length == 11 && (digits.StartsWith("7") || digits.StartsWith("8")))
                {
                    return $"+7 ({digits.Substring(1, 3)}) {digits.Substring(4, 3)}-{digits.Substring(7, 2)}-{digits.Substring(9, 2)}";
                }
                else if (digits.Length == 10)
                {
                    return $"+7 ({digits.Substring(0, 3)}) {digits.Substring(3, 3)}-{digits.Substring(6, 2)}-{digits.Substring(8, 2)}";
                }

                return PhoneNumber;
            }
        }

        public DateTime? LastAppointmentDate
        {
            get
            {
                return AppointmentStories?.OrderByDescending(a => a.Date).FirstOrDefault()?.Date;
            }
        }

        public int DaysSinceLastAppointment
        {
            get
            {
                if (LastAppointmentDate.HasValue)
                {
                    return (DateTime.Now - LastAppointmentDate.Value).Days;
                }
                return -1; // -1 означает, что приемов не было
            }
        }

        public string DaysSinceLastAppointmentDisplay
        {
            get
            {
                if (DaysSinceLastAppointment == -1)
                    return "Первый прием в клинике";
                else if (DaysSinceLastAppointment == 0)
                    return "Последний прием сегодня";
                else if (DaysSinceLastAppointment == 1)
                    return "1 день с последнего приема";
                else
                    return $"{DaysSinceLastAppointment} дней с последнего приема";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}