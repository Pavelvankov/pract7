using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Runtime.CompilerServices;

namespace pract7
{
    public class Patient : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        private int _idP = 0;
        public int IdP
        {
            get => _idP;
            set
            {
                if (_idP != value)
                {
                    _idP = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _nameP = "";
        public string NameP
        {
            get => _nameP;
            set
            {
                if (_nameP != value)
                {
                    _nameP = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _lastnameP = "";
        public string LastNameP
        {
            get => _lastnameP;
            set
            {
                if (_lastnameP != value)
                {
                    _lastnameP = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _middlenameP = "";
        public string MiddleNameP
        {
            get => _middlenameP;
            set
            {
                if (_middlenameP != value)
                {
                    _middlenameP = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _lastAppointment = "";
        public string LastAppointment
        {
            get => _lastAppointment;
            set
            {
                if(_lastAppointment != value)
                {
                    _lastAppointment = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _birthday = "";
        public string Birthday
        {
            get => _birthday;
            set
            {
                if (_birthday != value)
                {
                    _birthday = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _diagnosis = "";
        public string Diagnosis
        {
            get => _diagnosis;
            set
            {
                if (_diagnosis != value)
                {
                    _diagnosis = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _recomendations = "";
        public string Recomendations
        {
            get => _recomendations;
            set
            {
                if (_recomendations != value)
                {
                    _recomendations = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
