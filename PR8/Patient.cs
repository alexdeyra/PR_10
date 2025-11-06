using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PR8
{
    public class Patient : INotifyPropertyChanged
    {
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
                }
            }
        }

        private DateTime lastAppointment_ = DateTime.Now;
        public DateTime LastAppointment
        {
            get => lastAppointment_;
            set
            {
                if (lastAppointment_ != value)
                {
                    lastAppointment_ = value;
                    OnPropertyChanged();
                }
            }
        }

        private int lastDoctor_;
        public int LastDoctor
        {
            get => lastDoctor_;
            set
            {
                if (lastDoctor_ != value)
                {
                    lastDoctor_ = value;
                    OnPropertyChanged();
                }
            }
        }

        private string diagnosis_ = "Введите диагноз";
        public string Diagnosis
        {
            get => diagnosis_;
            set
            {
                if (diagnosis_ != value)
                {
                    diagnosis_ = value;
                    OnPropertyChanged();
                }
            }
        }

        private string recommendations_ = "Введите рекомендации";
        public string Recommendations
        {
            get => recommendations_;
            set
            {
                if (recommendations_ != value)
                {
                    recommendations_ = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}